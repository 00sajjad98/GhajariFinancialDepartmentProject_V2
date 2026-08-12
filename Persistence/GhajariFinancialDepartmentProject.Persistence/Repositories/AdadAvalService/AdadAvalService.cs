using Dapper;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.AdadAvalService
{
    public class AdadAvalService : IAdadAvalService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public AdadAvalService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<AdadAval> GetAdadAvalForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var time = DateTime.Now.ToString("yyyy-MM-dd");
                    return DbConnection.QueryAsync<AdadAval>("AdadAvalStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = time }, commandType: CommandType.StoredProcedure).Result.FirstOrDefault();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
