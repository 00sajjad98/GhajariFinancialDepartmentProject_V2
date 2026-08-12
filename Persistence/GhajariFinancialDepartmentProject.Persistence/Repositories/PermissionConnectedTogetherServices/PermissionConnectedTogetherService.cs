using System.Data;
using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PermissionConnectedTogetherService;
using GhajariFinancialDepartmentProject.Domain.DTOs.AdminPanel;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PermissionConnectedTogetherServices
{
    public class PermissionConnectedTogetherService : IPermissionConnectedTogetherService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public PermissionConnectedTogetherService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }


        #region NormalMethods


        public List<ShowPermissionConnectedTogetherDTO> GetAllShowPermissionConnectedTogetherDTOs()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.Query<ShowPermissionConnectedTogetherDTO>("PermissionConnectedFromViewStoreProcedure", param: new { @Number_Of_Query = 1 }, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public ShowPermissionConnectedTogetherDTO GetShowPermissionConnectedTogetherDTO(string id)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QuerySingleOrDefault<ShowPermissionConnectedTogetherDTO>("PermissionConnectedFromViewStoreProcedure", param: new { @Id = id, @Number_Of_Query = 2 }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public List<PermissionConnectedTogether> GetAllPermissionDetailForThisPermission(string permissionId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.Query<PermissionConnectedTogether>("PermissionConnectedTogetherStoreProcedure", param: new { @PermissionId = permissionId, @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public void DeletePermissionConncetedTogetherWithPermissionIdAndPermissionDetailId(string permissionId, string permissionDetailId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    DbConnection.Execute("PermissionConnectedTogetherStoreProcedure", param: new { @PermissionId = permissionId, @PermissionDetailId = permissionDetailId, @Number_Of_Query = 7 }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }

        }

        #endregion

        #region AsyncMethods

        public async Task<List<ShowPermissionConnectedTogetherDTO>> GetAllShowPermissionConnectedTogetherDTOsAsync()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<ShowPermissionConnectedTogetherDTO>("PermissionConnectedFromViewStoreProcedure", param: new { @Number_Of_Query = 1 }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<ShowPermissionConnectedTogetherDTO> GetShowPermissionConnectedTogetherDTOAsync(string id)
        {

            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return await DbConnection.QuerySingleOrDefaultAsync<ShowPermissionConnectedTogetherDTO>("PermissionConnectedFromViewStoreProcedure", param: new { @Id = id, @Number_Of_Query = 2 }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }

        }

        public async Task<List<PermissionConnectedTogether>> GetAllPermissionDetailForThisPermissionAsync(string permissionId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<PermissionConnectedTogether>("PermissionConnectedTogetherStoreProcedure", param: new { @PermissionId = permissionId, @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task DeletePermissionConncetedTogetherWithPermissionIdAndPermissionDetailIdAsync(string permissionId, string permissionDetailId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    await DbConnection.ExecuteAsync("PermissionConnectedTogetherStoreProcedure", param: new { @PermissionId = permissionId, @PermissionDetailId = permissionDetailId, @Number_Of_Query = 7 }, commandType: CommandType.StoredProcedure);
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
