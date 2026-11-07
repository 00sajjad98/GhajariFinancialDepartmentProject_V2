using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DescriptionOfCashDeskServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.DescriptionOfCashDeskServiecs
{
    public class DescriptionOfCashDeskServices: IDescriptionOfCashDeskServices
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public DescriptionOfCashDeskServices(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<List<DescriptionOfCashDesk>> GetAllDecriptionsForThisTime(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<DescriptionOfCashDesk>("DescriptionOfCashDeskStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
