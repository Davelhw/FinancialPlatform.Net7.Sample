using FinancialPlatform.Web.Data;

namespace FinancialPlatform.Web.Services
{
    public interface IUserActivitiesService
    {
        Task<List<TransMaster>?> GetUserAllTransAsync(string userId);
        Task<List<TransMaster>?> GetUserLast10TransAsync(string userId);
    }

    public class UserActivitiesService : IUserActivitiesService
    {

        private readonly ISqlDataAccess _sql;

        private readonly string sql_Q_UserLast10Trans = "select top 10 * from TransMaster where UserId = @userId ORDER BY TransDate DESC";
        private readonly string sql_Q_UserAllTrans = "select * from TransMaster where UserId = @userId ORDER BY TransDate DESC";

        public UserActivitiesService(ISqlDataAccess sqlDataAccess)
        {
            _sql = sqlDataAccess;
        }

        public async Task<List<TransMaster>?> GetUserLast10TransAsync(string userId)
        {
            var output = await _sql.LoadDataSQLAsync<TransMaster, dynamic>(sql_Q_UserLast10Trans, new { userId });

            return output;
        }

        public async Task<List<TransMaster>?> GetUserAllTransAsync(string userId)
        {
            var output = await _sql.LoadDataSQLAsync<TransMaster, dynamic>(sql_Q_UserAllTrans, new { userId });

            return output;
        }
    }
}
