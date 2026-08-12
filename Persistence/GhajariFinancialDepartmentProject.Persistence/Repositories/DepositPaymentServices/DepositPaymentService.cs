using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DepositPaymentServices;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.DepositPaymentServices
{
    public class DepositPaymentService : IDepositPaymentService
    {

        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public DepositPaymentService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<List<DepositPayment>> GetAllDepositForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<DepositPayment>("DepositPaymentStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
