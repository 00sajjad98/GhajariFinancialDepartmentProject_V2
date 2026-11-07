using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.TodayCashServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.TodayCashServices
{
    public class TodayCashServices : ITodayCashServices
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public TodayCashServices(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<long> GetTodayChashAsync(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    TodayChash dto = DbConnection.QueryAsync<TodayChash>("ChashDeskStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = date }, commandType: CommandType.StoredProcedure).Result.Single();
                    return ((dto is null) ? 0 : dto.TodayChashMoney);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
