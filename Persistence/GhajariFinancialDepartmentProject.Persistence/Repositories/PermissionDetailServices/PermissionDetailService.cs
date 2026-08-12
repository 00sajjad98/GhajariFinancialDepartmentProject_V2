using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PermissionDetailServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using Dapper;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PermissionDetailServices
{
    public class PermissionDetailService : IPermissionDetailService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public PermissionDetailService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public List<PermissionDetail> GetAllPermissionWhereParentIdIsNull()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.Query<PermissionDetail>("PermissionDetailStoreProcedure", param: new { @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<PermissionDetail>> GetAllPermissionWhereParentIdIsNullAsync()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<PermissionDetail>("PermissionDetailStoreProcedure", param: new { @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }

}
