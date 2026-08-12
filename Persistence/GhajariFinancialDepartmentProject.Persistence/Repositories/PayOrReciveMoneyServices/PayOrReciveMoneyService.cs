using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using Dapper;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PayOrReciveMoneyServices
{
    public class PayOrReciveMoneyService : IPayOrReciveMoneyService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public PayOrReciveMoneyService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<List<ReceivceOrPayMoney>> GetAllPaysForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var time = DateTime.Now.ToString("yyyy-MM-dd");
                    return DbConnection.QueryAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = time }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<ReceivceOrPayMoney>> GetAllRecivesForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var time = DateTime.Now.ToString("yyyy-MM-dd");
                    return DbConnection.QueryAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", param: new { @Number_Of_Query = 7, @DateCreated = time }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}