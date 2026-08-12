using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.DapperGeneric
{
    public class DapperGenericRepository<T> : IDapperGenericRepository<T> where T : BaseEntity
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public DapperGenericRepository(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        #region NormalMethods

        public List<T> GetAllEntities<T>(string storeProcedureName)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.Query<T>(storeProcedureName, param: new { @Number_Of_Query = 1 }, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }


        public T GetEntityById<T>(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QuerySingleOrDefault<T>(storeProcedureName, param: new { @Id = id, @Number_Of_Query = 2 }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }


        public void InsertEntity(string storeProcedureName, object parameter)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    DbConnection.Execute(storeProcedureName, parameter, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public void UpdateEntity(string storeProcedureName, object parameter)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    DbConnection.Execute(storeProcedureName, parameter, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public void DeleteEntityById(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    DbConnection.Execute(storeProcedureName, param: new { @Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        #endregion

        #region AsyncMethods

        public async Task<List<T>> GetAllEntitiesAsync<T>(string storeProcedureName)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<T>(storeProcedureName, param: new { @Number_Of_Query = 1 }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<T> GetEntityByIdAsync<T>(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return await DbConnection.QuerySingleOrDefaultAsync<T>(storeProcedureName, param: new { @Id = id, @Number_Of_Query = 2 }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }


        public async Task InsertEntityAsync(string storeProcedureName, object parameter)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    await DbConnection.ExecuteAsync(storeProcedureName, param: parameter, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task UpdateEntityAsync(string storeProcedureName, object parameter)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    await DbConnection.ExecuteAsync(storeProcedureName, param: parameter, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }


        public async Task DeleteEntityByIdAsync(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    await DbConnection.ExecuteAsync(storeProcedureName, param: new { @Id = id, @Number_Of_Query = 5 }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        #endregion

    }
}
