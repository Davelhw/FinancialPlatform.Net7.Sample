using Microsoft.Extensions.Options;
using FinancialPlatform.Core.Models;
using FinancialPlatform.Core.Requests;
using FinancialPlatform.Core.Responses;
using FinancialPlatform.Admin.Configurations;

namespace FinancialPlatform.Admin.Services
{
    public interface IAdmTopUpService
    {
        Task<TopUpReqStatusResponse> ApproveTopUpStatus(ApproveTopUpRequest model);
        Task<PaymentStatusUpdateResponse> GetTopUpStatusDetByReqId(long ReqId);
        Task<List<MerchantTopUpRequestPaymentDetModel>> Q_All_MerchantTopUpRequestPaymentDet(DateTime dtFr, DateTime dtTo, string ReqStatus);
        Task<MerchantTopUpRequestPaymentDetModel?> Q_MerchantTopUpRequestPaymentDet(string MerchantCode, string MerchantRefId);
        Task<TopUpInfoSummary?> Q_TopUpInfoSummary(DateTime dtFr, DateTime dtTo);
        Task<List<TopUpStatusModel>> Q_TopUpStatusList();
        Task<TopUpReqStatusResponse> RejectTopUpStatus(RejectTopUpRequest model);
    }

    public class AdmTopUpService : IAdmTopUpService
    {
        private readonly ISqlDataAccess _sql;
        private readonly AppSettings _appSettings;

        private readonly string SP_Q_TopUpInfoSummary = "Q_TopUpInfoSummary";

        private readonly string sql_QueryTopUpStatus = "select * from TopUpStatus where Seq >= @Seq order by Seq";
        private readonly string Sp_Query_MerchantTopUpRequestPaymentDet = "Q_All_MerchantTopUpRequestPaymentDet";
        private readonly string Sp_ApproveTopUpStatus = "p_ApproveTopUpStatus";
        //@ReqId, @ApproveReqStatus, @ReasonCode, @Remarks, @AdmUID

        private readonly string Sp_RejectTopUpStatus = "p_RejectTopUpStatus";
        //@ReqId, @RejectReqStatus, @ReasonCode, @Remarks, @AdmUID

        private readonly string Sp_QueryTopUpStatus = "p_QueryTopUpStatus";

        private readonly string Sp_Q_MerchantTopUpRequestPaymentDet = "Q_MerchantTopUpRequestPaymentDet";

        public AdmTopUpService(IOptions<AppSettings> appSettings, ISqlDataAccess sql)
        {
            _sql = sql;
            _appSettings = appSettings.Value;
        }

        public async Task<List<TopUpStatusModel>> Q_TopUpStatusList()
        {
            int Seq = 0;
            var output = await _sql.LoadDataSQLAsync<TopUpStatusModel, dynamic>(sql_QueryTopUpStatus, new { Seq });
            return output;
        }

        public async Task<List<MerchantTopUpRequestPaymentDetModel>> Q_All_MerchantTopUpRequestPaymentDet(DateTime dtFr, DateTime dtTo, string ReqStatus)
        {
            var output = await _sql.LoadDataSPAsync<MerchantTopUpRequestPaymentDetModel, dynamic>(Sp_Query_MerchantTopUpRequestPaymentDet, new { dtFr, dtTo, ReqStatus });
            return output;
        }

        public async Task<TopUpInfoSummary?> Q_TopUpInfoSummary(DateTime dtFr, DateTime dtTo)
        {
            var output = await _sql.LoadDataSPAsync<TopUpInfoSummary, dynamic>(SP_Q_TopUpInfoSummary, new { dtFr, dtTo });

            if (output != null)
            {
                if (output.Count > 0)
                {
                    return output[0];
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public async Task<MerchantTopUpRequestPaymentDetModel?> Q_MerchantTopUpRequestPaymentDet(string MerchantCode, string MerchantRefId)
        {
            var output = await _sql.LoadDataSPAsync<MerchantTopUpRequestPaymentDetModel, dynamic>(Sp_Q_MerchantTopUpRequestPaymentDet, new { MerchantCode, MerchantRefId });

            if (output != null)
            {
                if (output.Count > 0)
                {
                    return output[0];
                }
            }

            return null;
        }

        public async Task<TopUpReqStatusResponse> ApproveTopUpStatus(ApproveTopUpRequest model)
        {
            var output = await _sql.LoadDataSPAsync<TopUpReqStatusResponse, dynamic>(Sp_ApproveTopUpStatus, new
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
            var output = await _sql.LoadDataSPAsync<TopUpReqStatusResponse, dynamic>(Sp_RejectTopUpStatus, new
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
            var output = await _sql.LoadDataSPAsync<PaymentStatusUpdateResponse, dynamic>(Sp_QueryTopUpStatus, new { ReqId });
            return output[0];
        }
    }
}
