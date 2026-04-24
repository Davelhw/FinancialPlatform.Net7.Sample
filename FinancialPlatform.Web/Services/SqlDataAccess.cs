using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;


namespace FinancialPlatform.Web.Services
{
    public interface ISqlDataAccess
    {
        void CommitTransaction();
        void Dispose();
        string GetConnectionString();
        Task<List<T>> LoadDataSPAsync<T, U>(string sSql, U parameters);
        List<T> LoadDataSPInTransaction<T, U>(string sSql, U parameters);
        Task<List<T>> LoadDataSPInTransactionAsync<T, U>(string sSql, U parameters);
        Task<List<T>> LoadDataSQLAsync<T, U>(string sSql, U parameters);
        List<T> LoadDataSQLInTransaction<T, U>(string sSql, U parameters);
        Task<List<T>> LoadDataSQLInTransactionAsync<T, U>(string sSql, U parameters);
        List<T> LoadData_SP<T, U>(string storedProcedure, U parameters);
        List<T> LoadData_SQL<T, U>(string sSql, U parameters);
        void RollbackTransaction();
        Task<int> SaveDataSPAsync<T>(string storedProcedure, T parameters);
        void SaveDataSPInTransaction<T>(string storedProcedure, T parameters);
        Task<int> SaveDataSPInTransactionAsync<T>(string storedProcedure, T parameters);
        Task<int> SaveDataSQLAsync<T>(string sSql, T parameters);
        void SaveDataSQLInTransaction<T>(string sSql, T parameters);
        Task<int> SaveDataSQLInTransactionAsync<T>(string sSql, T parameters);
        void SaveData_SP<T>(string storedProcedure, T parameters);
        void SaveData_SQL<T>(string sSql, T parameters);
        void StartTransaction();
    }

    public class SqlDataAccess : IDisposable, ISqlDataAccess
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SqlDataAccess> _logger;
        private IDbConnection _connection;
        private IDbTransaction _transaction;
        private bool isClosed = false;

        public SqlDataAccess(
            IConfiguration configuration,
            ILogger<SqlDataAccess> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string GetConnectionString()
        {
            return _configuration.GetConnectionString("FinancialPlatformDbContextConnection");
        }

        public List<T> LoadData_SP<T, U>(string storedProcedure, U parameters)
        {
            string connectionString = GetConnectionString();

            using IDbConnection connection = new SqlConnection(connectionString);
            List<T> rows = connection.Query<T>(storedProcedure, parameters,
                commandType: CommandType.StoredProcedure).ToList();

            return rows;
        }

        public List<T> LoadData_SQL<T, U>(string sSql, U parameters)
        {
            string connectionString = GetConnectionString();

            using IDbConnection connection = new SqlConnection(connectionString);
            List<T> rows = connection.Query<T>(sSql, parameters,
                commandType: CommandType.Text).ToList();

            return rows;
        }

        public void SaveData_SP<T>(string storedProcedure, T parameters)
        {
            string connectionString = GetConnectionString();

            using IDbConnection connection = new SqlConnection(connectionString);
            connection.Execute(storedProcedure, parameters,
                commandType: CommandType.StoredProcedure);
        }

        public void SaveData_SQL<T>(string sSql, T parameters)
        {
            string connectionString = GetConnectionString();

            using IDbConnection connection = new SqlConnection(connectionString);
            connection.Execute(sSql, parameters,
                commandType: CommandType.Text);
        }

        public async Task<int> SaveDataSPAsync<T>(string storedProcedure, T parameters)
        {
            string connectionString = GetConnectionString();
            using IDbConnection connection = new SqlConnection(connectionString);

            return await connection.ExecuteAsync(storedProcedure, parameters,
                    commandType: CommandType.StoredProcedure);
        }

        public async Task<int> SaveDataSQLAsync<T>(string sSql, T parameters)
        {
            string connectionString = GetConnectionString();
            using IDbConnection connection = new SqlConnection(connectionString);

            return await connection.ExecuteAsync(sSql, parameters,
                    commandType: CommandType.Text);
        }

        public async Task<List<T>> LoadDataSPAsync<T, U>(string sSql, U parameters)
        {
            string connectionString = GetConnectionString();
            using IDbConnection connection = new SqlConnection(connectionString);

            var rows = await connection.QueryAsync<T>(sSql, parameters,
                commandType: CommandType.StoredProcedure);

            return rows.ToList();
        }

        public async Task<List<T>> LoadDataSQLAsync<T, U>(string sSql, U parameters)
        {
            string connectionString = GetConnectionString();
            using IDbConnection connection = new SqlConnection(connectionString);

            var rows = await connection.QueryAsync<T>(sSql, parameters,
                commandType: CommandType.Text);

            return rows.ToList();
        }

        public void StartTransaction()
        {
            string connectionString = GetConnectionString();

            _connection = new SqlConnection(connectionString);
            _connection.Open();

            _transaction = _connection.BeginTransaction();

            isClosed = false;
        }



        public List<T> LoadDataSQLInTransaction<T, U>(string sSql, U parameters)
        {
            List<T> rows = _connection.Query<T>(sSql, parameters,
                commandType: CommandType.Text, transaction: _transaction).ToList();

            return rows;
        }

        public List<T> LoadDataSPInTransaction<T, U>(string sSql, U parameters)
        {
            List<T> rows = _connection.Query<T>(sSql, parameters,
                commandType: CommandType.StoredProcedure, transaction: _transaction).ToList();

            return rows;
        }

        public async Task<List<T>> LoadDataSQLInTransactionAsync<T, U>(string sSql, U parameters)
        {
            var rows = await _connection.QueryAsync<T>(sSql, parameters,
                commandType: CommandType.Text, transaction: _transaction);

            return rows.ToList();
        }

        public async Task<List<T>> LoadDataSPInTransactionAsync<T, U>(string sSql, U parameters)
        {
            var rows = await _connection.QueryAsync<T>(sSql, parameters,
                commandType: CommandType.StoredProcedure, transaction: _transaction);

            return rows.ToList();
        }

        public void SaveDataSPInTransaction<T>(string storedProcedure, T parameters)
        {
            _connection.Execute(storedProcedure, parameters,
                    commandType: CommandType.StoredProcedure, transaction: _transaction);
        }

        public async Task<int> SaveDataSPInTransactionAsync<T>(string storedProcedure, T parameters)
        {
            return await _connection.ExecuteAsync(storedProcedure, parameters,
                    commandType: CommandType.StoredProcedure, transaction: _transaction);
        }



        public void SaveDataSQLInTransaction<T>(string sSql, T parameters)
        {
            _connection.Execute(sSql, parameters,
                    commandType: CommandType.StoredProcedure, transaction: _transaction);
        }
        public async Task<int> SaveDataSQLInTransactionAsync<T>(string sSql, T parameters)
        {
            return await _connection.ExecuteAsync(sSql, parameters,
                    commandType: CommandType.StoredProcedure, transaction: _transaction);
        }

        public void CommitTransaction()
        {
            _transaction?.Commit();
            _connection?.Close();

            isClosed = true;
        }

        public void RollbackTransaction()
        {
            _transaction?.Rollback();
            _connection?.Close();

            isClosed = true;
        }

        public void Dispose()
        {
            if (isClosed == false)
            {
                try
                {
                    CommitTransaction();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Commit transaction failed in the dispose method.");
                }
            }

            _transaction = null;
            _connection = null;
        }
    }
}
