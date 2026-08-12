using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.UserPermissionServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.Users;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using Dapper;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.UserPermissionServices
{
    public class UserPermissionService : IUserPermissionService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public UserPermissionService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        #region NormalMethods
        public List<UserPermission> FindPermissionsByUserId(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.Query<UserPermission>(storeProcedureName, param: new { @UserId = id, @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public List<UserPermissionsFromViewSQL> findPermissionsByUserIdFromViewSQL(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.Query<UserPermissionsFromViewSQL>(storeProcedureName, param: new { @Id = id, @Number_Of_Query = 2 }, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public void DeleteUserPermission(string userId, string permissionId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    DbConnection.Execute("UserPermissionStoreProcedure", param: new { @PermissionId = permissionId, @UserId = userId, @Number_Of_Query = 7 }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        #endregion

        #region AsyncMethods

        public async Task<List<UserPermission>> FindPermissionsByUserIdAsync(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<UserPermission>(storeProcedureName, param: new { @UserId = id, @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<UserPermissionsFromViewSQL>> findPermissionsByUserIdFromViewSQLAsync(string storeProcedureName, string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<UserPermissionsFromViewSQL>(storeProcedureName, param: new { @Id = id, @Number_Of_Query = 2 }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task DeleteUserPermissionAsync(string userId, string permissionId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    await DbConnection.ExecuteAsync("UserPermissionStoreProcedure", param: new { @PermissionId = permissionId, @UserId = userId, @Number_Of_Query = 7 }, commandType: CommandType.StoredProcedure);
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
