using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.Deposit
{
    public class DepositService : IDepositService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public DepositService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }


        public async Task<List<DepositPayment>> GetAllTodaysDepositToSamanBank()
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

        public async Task<List<DepositPayment2>> GetAllTodaysDeposit2SamanBank()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<DepositPayment2>("Deposit2StoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
