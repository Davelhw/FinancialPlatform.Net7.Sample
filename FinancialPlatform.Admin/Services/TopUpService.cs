using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancialPlatform.Core.InputModels;
using FinancialPlatform.Core.Models;
using FinancialPlatform.Admin.Authorization;
using FinancialPlatform.Admin.Configurations;
using FinancialPlatform.Admin.Helpers;

namespace FinancialPlatform.Admin.Services
{
    public interface ITopUpService
    {
        string CreateMD5(string ApiKey, string MerchantRefId, string CurrencyCode, decimal RequestAmt, DateTime RequestDateTime);
        List<MerchantTopUpRequestDataModel> CreateMerchantTopUpRequest(MerchantTopUpRequestModel merchantTopUpRequest, string MerchantCode, string ReqStatus, string MerchantTopUpUrl, string ReqToken);
        Task<MerchantTopUpResponseModel> MerchantTopUpRequest(MerchantTopUpRequestModel merchantTopUpRequest);
        List<MerchantApiConfigModel> QueryMerchantApiConfigModel_ApiKeyApiSecret(string ApiKey, string ApiSecret);
        List<MerchantApiConfigModel> QueryMerchantApiConfigModel_MerchantCode(string MerchantCode);
        Task<List<MerchantBankListModel>> QueryMerchantBankList(string MerchantCode, decimal TopUpAmt);
        Task<List<MerchantTopUpRequestPaymentDetModel>> QueryMerchantTopUpRequestPaymentDet(string MerchantCode, string MerchantRefId);
        Task<MerchantTopUpRequestDataModel?> QueryMerchantTopUpRequest_MerchantCodeRefId(string MerchantCode, string MerchantRefId);
        Task<List<PaymentMethodModel>> QueryPaymentMethod(short IsActive = 1);
        Task<List<TopUpRequestPaymentModel>> UpdateTopUpRequestPayment(InputMerchantTopUpPaymentModel inputMerchantTopUpPayment);
    }

    public class TopUpService : ITopUpService
    {

        private readonly ISqlDataAccess sqlDataAccess;
        private readonly IJwtUtils jwtUtils;
        private readonly AppSettings appSettings;

        private readonly string BaseUrl = "https://api.example.com/";
        private readonly string Sp_QueryMerchantBankList = "q_MerchantBankList";
        private readonly string Sql_QueryMerchantApiConfig_MerchantCode = "select * from MerchantApiConfig where MerchantCode = @MerchantCode";
        private readonly string Sql_QueryMerchantApiConfig_ApiKeyApiSecret = "select * from MerchantApiConfig where ApiKey = @ApiKey AND ApiSecret = @ApiSecret";
        private readonly string Sql_MerchantTopUpRequestPaymentDet = "select * from v_MerchantTopUpRequestPaymentDet WHERE MerchantCode = @MerchantCode AND MerchantRefId = @MerchantRefId";
        //private readonly string Sql_QueryMerchantTopUpRequest_MerchantCodeRefId = "SELECT* FROM MerchantTopUpRequest WHERE MerchantCode = @MerchantCode AND MerchantRefId = @MerchantRefId";
        private readonly string Sp_QueryMerchantTopUpRequest = "q_MerchantTopUpRequest";
        private readonly string Sp_CreateMerchantTopUpRequest = "p_CreateMerchantTopUpRequest";
        private readonly string Sql_QueryPaymentMethod = "select * from PaymentMethod where IsActive = @IsActive";
        private readonly string Sp_UpdateTopUpRequestPayment = "p_UpdateTopUpRequestPayment";

        public TopUpService(IOptions<AppSettings> _appSettings, ISqlDataAccess _sqlDataAccess, IJwtUtils _jwtUtils)
        {
            sqlDataAccess = _sqlDataAccess;
            jwtUtils = _jwtUtils;
            appSettings = _appSettings.Value;
        }

        public async Task<List<PaymentMethodModel>> QueryPaymentMethod(Int16 IsActive = 1)
        {

            var output = await sqlDataAccess.LoadDataSQLAsync<PaymentMethodModel, dynamic>(Sql_QueryPaymentMethod, new { IsActive });
            return output;

        }

        public async Task<List<MerchantTopUpRequestPaymentDetModel>> QueryMerchantTopUpRequestPaymentDet(string MerchantCode, string MerchantRefId)
        {

            var output = await sqlDataAccess.LoadDataSQLAsync<MerchantTopUpRequestPaymentDetModel, dynamic>(Sql_MerchantTopUpRequestPaymentDet, new { MerchantCode, MerchantRefId });
            return output;

        }

        public async Task<List<TopUpRequestPaymentModel>> UpdateTopUpRequestPayment(InputMerchantTopUpPaymentModel inputMerchantTopUpPayment)
        {

            var output = await sqlDataAccess.LoadDataSPAsync<TopUpRequestPaymentModel, dynamic>(Sp_UpdateTopUpRequestPayment,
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

            var output = await sqlDataAccess.LoadDataSPAsync<MerchantBankListModel, dynamic>(Sp_QueryMerchantBankList, new { MerchantCode, TopUpAmt });
            return output;

        }

        public async Task<MerchantTopUpResponseModel> MerchantTopUpRequest(MerchantTopUpRequestModel merchantTopUpRequest)
        {
            MerchantTopUpResponseModel merchantTopUpResponse = new();

            List<MerchantApiConfigModel> merchantApiConfig = QueryMerchantApiConfigModel_ApiKeyApiSecret(merchantTopUpRequest.ApiKey, merchantTopUpRequest.ApiSecret);

            if (merchantApiConfig.Count == 1)
            {
                var MerchantTopUpRequestData = await QueryMerchantTopUpRequest_MerchantCodeRefId(merchantApiConfig[0].MerchantCode, merchantTopUpRequest.MerchantRefId);

                string Md5CheckSum = CreateMD5(merchantTopUpRequest.ApiKey, merchantTopUpRequest.MerchantRefId, merchantTopUpRequest.CurrencyCode, merchantTopUpRequest.RequestAmt, merchantTopUpRequest.RequestDateTime);

                if (MerchantTopUpRequestData == null)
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

                        string TopUpUrl = BaseUrl + merchantApiConfig[0].MerchantTopUpUrl + MerchantCodeRefId;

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
            var output = sqlDataAccess.LoadData_SP<MerchantTopUpRequestDataModel, dynamic>(Sp_CreateMerchantTopUpRequest,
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

        public async Task<MerchantTopUpRequestDataModel?> QueryMerchantTopUpRequest_MerchantCodeRefId(string MerchantCode, string MerchantRefId)
        {
            var output = await sqlDataAccess.LoadDataSPAsync<MerchantTopUpRequestDataModel, dynamic>(Sp_QueryMerchantTopUpRequest, new { MerchantCode, MerchantRefId });

            if (output != null)
            {
                if (output.Count > 0)
                {
                    return output[0];
                }
            }
            return null;
        }

        public List<MerchantApiConfigModel> QueryMerchantApiConfigModel_MerchantCode(string MerchantCode)
        {
            var output = sqlDataAccess.LoadData_SQL<MerchantApiConfigModel, dynamic>(Sql_QueryMerchantApiConfig_MerchantCode, new { MerchantCode });
            return output;
        }


        public List<MerchantApiConfigModel> QueryMerchantApiConfigModel_ApiKeyApiSecret(string ApiKey, string ApiSecret)
        {
            var output = sqlDataAccess.LoadData_SQL<MerchantApiConfigModel, dynamic>(Sql_QueryMerchantApiConfig_ApiKeyApiSecret, new { ApiKey, ApiSecret });
            return output;
        }

    }
}
