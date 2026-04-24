using FinancialPlatform.Web.Dtos;

namespace FinancialPlatform.Web.Services
{
    public interface ICardService
    {
        Task<List<UserCardDetDto>> GetListMemberCardsDetailAsync(string UserId);
        Task<UserCardDetDto?> GetMemberCardDetailAsync(string WalletCode, string UserId);
    }

    public class CardService : ICardService
    {
        private readonly ISqlDataAccess _sql;
        private readonly ILogger<CardService> _logger;

        public CardService(ISqlDataAccess sql, ILogger<CardService> logger)
        {
            _sql = sql;
            _logger = logger;
        }

        private readonly string sql_GetMemberCardDetail = "SELECT * FROM v_MemberWalletBalance where UserId = @UserId order by Seq";
        private readonly string sql_GetListMemberCardsDetail = "SELECT * FROM v_MemberWalletBalance where WalletCode = @WalletCode AND UserId = @UserId";


        public async Task<UserCardDetDto?> GetMemberCardDetailAsync(string WalletCode, string UserId)
        {
            var output = await _sql.LoadDataSQLAsync<UserCardDetDto, dynamic>(sql_GetListMemberCardsDetail, new { WalletCode, UserId });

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

        public async Task<List<UserCardDetDto>> GetListMemberCardsDetailAsync(string UserId)
        {
            var output = await _sql.LoadDataSQLAsync<UserCardDetDto, dynamic>(sql_GetListMemberCardsDetail, new { UserId });
            return output;
        }

    }
}
