using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FinancialPlatform.Admin.Authorization;
using FinancialPlatform.Admin.Helpers;
using FinancialPlatform.Admin.Models;
using FinancialPlatform.Admin.Requests;
using FinancialPlatform.Admin.Responses;
using FinancialPlatform.Admin.Services;

namespace FinancialPlatform.Admin.Services
{
    public interface IAdminService
    {
        Task<TopUpReqStatusResponse> ApproveTopUpStatus(ApproveTopUpRequest model);
        Task<PaymentStatusUpdateResponse> GetTopUpStatusDetByReqId(long ReqId);
        Task<List<MerchantTopUpRequestPaymentDetModel>> Q_All_MerchantTopUpRequestPaymentDet(DateTime dtFr, DateTime dtTo);
        Task<List<TopUpStatusModel>> Q_TopUpStatusList();
        Task<TopUpReqStatusResponse> RejectTopUpStatus(RejectTopUpRequest model);
    }

    public class AdminService : IAdminService
    {
        private readonly ISqlDataAccess sqlDataAccess;
        //private readonly IJwtUtils jwtUtils;
        private readonly AppSettings appSettings;

        private readonly string BaseUrl = "https://api.example.com/";
        private readonly string sql_QueryTopUpStatus = "select * from TopUpStatus where Seq >= @Seq order by Seq";
        private readonly string Sp_Query_MerchantTopUpRequestPaymentDet = "Q_All_MerchantTopUpRequestPaymentDet";

        private readonly string Sp_ApproveTopUpStatus = "p_ApproveTopUpStatus";
        //@ReqId, @ApproveReqStatus, @ReasonCode, @Remarks, @AdmUID

        private readonly string Sp_RejectTopUpStatus = "p_RejectTopUpStatus";
        //@ReqId, @RejectReqStatus, @ReasonCode, @Remarks, @AdmUID

        private readonly string Sp_QueryTopUpStatus = "p_QueryTopUpStatus";

        //private readonly string Sql_QueryMerchantTopUpRequest_MerchantCodeRefId = "SELECT* FROM MerchantTopUpRequest WHERE MerchantCode = @MerchantCode AND MerchantRefId = @MerchantRefId";
        private readonly string Sp_QueryMerchantTopUpRequest = "q_MerchantTopUpRequest";
        private readonly string Sp_CreateMerchantTopUpRequest = "p_CreateMerchantTopUpRequest";
        private readonly string Sql_QueryPaymentMethod = "select * from PaymentMethod where IsActive = @IsActive";
        private readonly string Sp_UpdateTopUpRequestPayment = "p_UpdateTopUpRequestPayment";

        public AdminService(IOptions<AppSettings> _appSettings, ISqlDataAccess _sqlDataAccess)
        {
            sqlDataAccess = _sqlDataAccess;
            //jwtUtils = _jwtUtils;
            appSettings = _appSettings.Value;
        }

        public async Task<List<TopUpStatusModel>> Q_TopUpStatusList()
        {
            int Seq = 0;
            var output = await sqlDataAccess.LoadDataSQLAsync<TopUpStatusModel, dynamic>(sql_QueryTopUpStatus, new { Seq });
            return output;
        }

        public async Task<List<MerchantTopUpRequestPaymentDetModel>> Q_All_MerchantTopUpRequestPaymentDet(DateTime dtFr, DateTime dtTo)
        {
            var output = await sqlDataAccess.LoadDataSPAsync<MerchantTopUpRequestPaymentDetModel, dynamic>(Sp_Query_MerchantTopUpRequestPaymentDet, new { dtFr, dtTo });
            return output;
        }

        public async Task<TopUpReqStatusResponse> ApproveTopUpStatus(ApproveTopUpRequest model)
        {
            var output = await sqlDataAccess.LoadDataSPAsync<TopUpReqStatusResponse, dynamic>(Sp_ApproveTopUpStatus, new
            {
                model.ReqId,
                model.ApproveReqStatus,
                model.ReasonCode,
                model.Remarks,
                model.AdmUID
            });
            return output[0];
        }

        public async Task<TopUpReqStatusResponse> RejectTopUpStatus(RejectTopUpRequest model)
        {
            var output = await sqlDataAccess.LoadDataSPAsync<TopUpReqStatusResponse, dynamic>(Sp_RejectTopUpStatus, new
            {
                model.ReqId,
                model.RejectReqStatus,
                model.ReasonCode,
                model.Remarks,
                model.AdmUID
            });
            return output[0];
        }

        public async Task<PaymentStatusUpdateResponse> GetTopUpStatusDetByReqId(long ReqId)
        {
            var output = await sqlDataAccess.LoadDataSPAsync<PaymentStatusUpdateResponse, dynamic>(Sp_QueryTopUpStatus, new { ReqId });
            return output[0];
        }

    }
}
