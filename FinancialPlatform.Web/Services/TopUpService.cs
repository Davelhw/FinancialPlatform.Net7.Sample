using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancialPlatform.Web.InputModels;
using FinancialPlatform.Web.Models;
using FinancialPlatform.Web.Models.Enums;
using FinancialPlatform.Web.Helpers;
using FinancialPlatform.Web.Configurations;
using Org.BouncyCastle.Asn1.Ocsp;
using FinancialPlatform.Web.Dtos;

namespace FinancialPlatform.Web.Services
{
    public interface ITopUpService
    {
        string CreateMD5(string ApiKey, string MerchantRefId, string CurrencyCode, decimal RequestAmt, DateTime RequestDateTime);
        List<MerchantTopUpRequestDataModel> CreateMerchantTopUpRequest(MerchantTopUpRequestModel merchantTopUpRequest, string MerchantCode, string ReqStatus, string MerchantTopUpUrl, string ReqToken);
        Task<MerchantTopUpResponseModel> MerchantTopUpRequest(MerchantTopUpRequestModel merchantTopUpRequest, string baseurl);
        List<MerchantApiConfigModel> QueryMerchantApiConfigModel_ApiKeyApiSecret(string ApiKey, string ApiSecret);
        List<MerchantApiConfigModel> QueryMerchantApiConfigModel_MerchantCode(string MerchantCode);
        Task<List<MerchantBankListModel>> QueryMerchantBankList(string MerchantCode, decimal TopUpAmt);
        Task<List<MerchantTopUpRequestPaymentDetModel>> QueryMerchantTopUpRequestPaymentDet(string MerchantCode, string MerchantRefId);
        Task<List<MerchantTopUpRequestDataModel>> QueryMerchantTopUpRequest_MerchantCodeRefId(string MerchantCode, string MerchantRefId);
        Task<List<PaymentMethodModel>> QueryPaymentMethod(short IsActive = 1);
        Task<List<TopUpRequestPaymentModel>> UpdateTopUpRequestPayment(InputMerchantTopUpPaymentModel inputMerchantTopUpPayment);
    }

    public class TopUpService : ITopUpService
    {
        private readonly ISqlDataAccess _sql;
        private readonly IJwtUtils jwtUtils;
        private readonly AppSettings appSettings;

        private readonly string Sp_QueryMerchantBankList = "q_MerchantBankList";
        private readonly string Sql_QueryMerchantApiConfig_MerchantCode = "select * from MerchantApiConfig where MerchantCode = @MerchantCode";
        private readonly string Sql_QueryMerchantApiConfig_ApiKeyApiSecret = "select * from MerchantApiConfig where ApiKey = @ApiKey AND ApiSecret = @ApiSecret";
        private readonly string Sql_MerchantTopUpRequestPaymentDet = "select * from v_MerchantTopUpRequestPaymentDet WHERE MerchantCode = @MerchantCode AND MerchantRefId = @MerchantRefId";
        //private readonly string Sql_QueryMerchantTopUpRequest_MerchantCodeRefId = "SELECT* FROM MerchantTopUpRequest WHERE MerchantCode = @MerchantCode AND MerchantRefId = @MerchantRefId";
        private readonly string Sp_QueryMerchantTopUpRequest = "q_MerchantTopUpRequest";
        private readonly string Sp_CreateMerchantTopUpRequest = "p_CreateMerchantTopUpRequest";
        private readonly string Sql_QueryPaymentMethod = "select * from PaymentMethod where IsActive = @IsActive";
        private readonly string Sp_UpdateTopUpRequestPayment = "p_UpdateTopUpRequestPayment";

        public TopUpService(IOptions<AppSettings> _appSettings, ISqlDataAccess sql, IJwtUtils _jwtUtils)
        {
            _sql = sql;
            jwtUtils = _jwtUtils;
            appSettings = _appSettings.Value;
        }

        public async Task<List<PaymentMethodModel>> QueryPaymentMethod(Int16 IsActive = 1)
        {

            var output = await _sql.LoadDataSQLAsync<PaymentMethodModel, dynamic>(Sql_QueryPaymentMethod, new { IsActive });
            return output;

        }

        public async Task<List<MerchantTopUpRequestPaymentDetModel>> QueryMerchantTopUpRequestPaymentDet(string MerchantCode, string MerchantRefId)
        {

            var output = await _sql.LoadDataSQLAsync<MerchantTopUpRequestPaymentDetModel, dynamic>(Sql_MerchantTopUpRequestPaymentDet, new { MerchantCode, MerchantRefId });
            return output;

        }

        public async Task<List<TopUpRequestPaymentModel>> UpdateTopUpRequestPayment(InputMerchantTopUpPaymentModel inputMerchantTopUpPayment)
        {

            var output = await _sql.LoadDataSPAsync<TopUpRequestPaymentModel, dynamic>(Sp_UpdateTopUpRequestPayment,
                new
                {
                    inputMerchantTopUpPayment.ReqId,
                    inputMerchantTopUpPayment.MBCode,
                    inputMerchantTopUpPayment.PMCode,
                    inputMerchantTopUpPayment.PaymentRefNo,
                    inputMerchantTopUpPayment.PaymentImgPath,
                    inputMerchantTopUpPayment.PaymentImgOriFilename,
                    inputMerchantTopUpPayment.PaymentImgNewFilename,
                    inputMerchantTopUpPayment.PaymentImgVirtualPath,
                });
            return output;

        }

        public async Task<List<MerchantBankListModel>> QueryMerchantBankList(string MerchantCode, decimal TopUpAmt)
        {

            var output = await _sql.LoadDataSPAsync<MerchantBankListModel, dynamic>(Sp_QueryMerchantBankList, new { MerchantCode, TopUpAmt });
            return output;

        }

        public async Task<MerchantTopUpResponseModel> MerchantTopUpRequest(MerchantTopUpRequestModel merchantTopUpRequest, string baseurl)
        {
            MerchantTopUpResponseModel merchantTopUpResponse = new();

            List<MerchantApiConfigModel> merchantApiConfig = QueryMerchantApiConfigModel_ApiKeyApiSecret(merchantTopUpRequest.ApiKey, merchantTopUpRequest.ApiSecret);

            if (merchantApiConfig.Count == 1)
            {
                List<MerchantTopUpRequestDataModel> MerchantTopUpRequestData = await QueryMerchantTopUpRequest_MerchantCodeRefId(merchantApiConfig[0].MerchantCode, merchantTopUpRequest.MerchantRefId);

                string Md5CheckSum = CreateMD5(merchantTopUpRequest.ApiKey, merchantTopUpRequest.MerchantRefId, merchantTopUpRequest.CurrencyCode, merchantTopUpRequest.RequestAmt, merchantTopUpRequest.RequestDateTime);

                if (MerchantTopUpRequestData.Count > 0)
                {
                    merchantTopUpResponse.MerchantRefId = merchantTopUpRequest.MerchantRefId;
                    merchantTopUpResponse.TopUpStatus = "ERROR";
                    merchantTopUpResponse.TopUpStatusCode = "ERR002";
                    merchantTopUpResponse.TopUpStatusMsg = "Duplicate Request!";
                }
                else
                {
                    if (Md5CheckSum != merchantTopUpRequest.CheckSum)
                    {
                        merchantTopUpResponse.MerchantRefId = merchantTopUpRequest.MerchantRefId;
                        merchantTopUpResponse.TopUpStatus = "ERROR";
                        merchantTopUpResponse.TopUpStatusCode = "ERR003";
                        merchantTopUpResponse.TopUpStatusMsg = "Invalid checksum data!";
                    }
                    else
                    {
                        //Now save records
                        string ReqStatus = "N";
                        string MerchantCodeRefId = merchantApiConfig[0].MerchantCode + "." + merchantTopUpRequest.MerchantRefId;
                        string Token = jwtUtils.GenerateTopUpJwtToken(MerchantCodeRefId);


                        string TopUpUrl = baseurl + merchantApiConfig[0].MerchantTopUpUrl + MerchantCodeRefId;

                        List<MerchantTopUpRequestDataModel> ReturnMerchantTopUpRequestData = CreateMerchantTopUpRequest(merchantTopUpRequest, merchantApiConfig[0].MerchantCode, ReqStatus, TopUpUrl, Token);

                        if (ReturnMerchantTopUpRequestData.Count == 1)
                        {
                            merchantTopUpResponse.MerchantRefId = merchantTopUpRequest.MerchantRefId;
                            merchantTopUpResponse.TopUpStatus = "OK";
                            merchantTopUpResponse.TopUpStatusCode = "OK";
                            merchantTopUpResponse.TopUpStatusMsg = "Request Accepted!";
                            merchantTopUpResponse.TopUpUrl = TopUpUrl;
                            merchantTopUpResponse.Token = Token;
                        }
                        else
                        {
                            merchantTopUpResponse.MerchantRefId = merchantTopUpRequest.MerchantRefId;
                            merchantTopUpResponse.TopUpStatus = "ERROR";
                            merchantTopUpResponse.TopUpStatusCode = "ERR004";
                            merchantTopUpResponse.TopUpStatusMsg = "Multiple Requests!";
                        }
                    }
                }
                //merchantApiConfig[0].MerchantCode;
                //merchantApiConfig[0].ApiKey;
                //merchantApiConfig[0].ApiSecret;
                //merchantApiConfig[0].Crypto;
                //merchantApiConfig[0].EncryptKey;
                //merchantApiConfig[0].DecryptKey;
                //merchantApiConfig[0].CurrencyCode;

                //Valid ApiKey & ApiSecret

            }
            else
            {
                merchantTopUpResponse.MerchantRefId = merchantTopUpRequest.MerchantRefId;
                merchantTopUpResponse.TopUpStatus = "ERROR";
                merchantTopUpResponse.TopUpStatusCode = "ERR001";
                merchantTopUpResponse.TopUpStatusMsg = "Invalid API Key or Secret!";
            }


            return merchantTopUpResponse;
        }

        public string CreateMD5(string ApiKey, string MerchantRefId, string CurrencyCode, decimal RequestAmt, DateTime RequestDateTime)
        {

            string input = ApiKey.ToLower() + "T1" + MerchantRefId.ToLower() + "T2" + CurrencyCode + "T3" + RequestAmt.ToString("00000000.00") + "T4" + RequestDateTime.ToString("yyyyMMddhhmmss");

            // Use input string to calculate MD5 hash
            using System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
            byte[] hashBytes = md5.ComputeHash(inputBytes);

            // Convert the byte array to hexadecimal string
            StringBuilder sb = new();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                sb.Append(hashBytes[i].ToString("X2"));
            }
            return sb.ToString();
        }

        public List<MerchantTopUpRequestDataModel> CreateMerchantTopUpRequest(MerchantTopUpRequestModel merchantTopUpRequest, string MerchantCode, string ReqStatus, string MerchantTopUpUrl, string ReqToken)
        {
            var output = _sql.LoadData_SP<MerchantTopUpRequestDataModel, dynamic>(Sp_CreateMerchantTopUpRequest,
                new
                {
                    MerchantCode,
                    merchantTopUpRequest.MerchantRefId,
                    merchantTopUpRequest.CurrencyCode,
                    merchantTopUpRequest.RequestAmt,
                    merchantTopUpRequest.RequestDateTime,
                    merchantTopUpRequest.RequesterIp,
                    merchantTopUpRequest.CheckSum,
                    merchantTopUpRequest.MUserId,
                    merchantTopUpRequest.TUserId,
                    merchantTopUpRequest.AuthToken,
                    merchantTopUpRequest.RequesterName,
                    ReqStatus,
                    MerchantTopUpUrl,
                    ReqToken
                });
            return output;
        }

        public async Task<List<MerchantTopUpRequestDataModel>> QueryMerchantTopUpRequest_MerchantCodeRefId(string MerchantCode, string MerchantRefId)
        {

            List<MerchantTopUpRequestDataModel> output = await _sql.LoadDataSPAsync<MerchantTopUpRequestDataModel, dynamic>(Sp_QueryMerchantTopUpRequest, new { MerchantCode, MerchantRefId });

            return output;
        }

        //public async Task<List<MerchantTopUpDetailsDto>> QueryMerchantTopUpDetail(MerchantRefDto req)
        //{
        //    List<MerchantApiConfigModel> merchantApiConfig = QueryMerchantApiConfigModel_ApiKeyApiSecret(req.ApiKey, req.ApiSecret);

        //    List<MerchantTopUpDetailsDto> output = new();
        //    if (merchantApiConfig.Count == 1)
        //    {
        //        output = await _sql.LoadDataSPAsync<MerchantTopUpDetailsDto, dynamic>(Sp_QueryMerchantTopUpRequest, new { req.MerchantCode, req.MerchantRefId });
        //    }

        //    return output;
        //}

        public List<MerchantApiConfigModel> QueryMerchantApiConfigModel_MerchantCode(string MerchantCode)
        {
            var output = _sql.LoadData_SQL<MerchantApiConfigModel, dynamic>(Sql_QueryMerchantApiConfig_MerchantCode, new { MerchantCode });
            return output;
        }


        public List<MerchantApiConfigModel> QueryMerchantApiConfigModel_ApiKeyApiSecret(string ApiKey, string ApiSecret)
        {
            var output = _sql.LoadData_SQL<MerchantApiConfigModel, dynamic>(Sql_QueryMerchantApiConfig_ApiKeyApiSecret, new { ApiKey, ApiSecret });
            return output;
        }

    }
}
