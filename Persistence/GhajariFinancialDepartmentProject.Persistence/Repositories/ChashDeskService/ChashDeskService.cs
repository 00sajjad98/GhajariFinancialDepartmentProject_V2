using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CashDeskService;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using Dapper;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.ChashDeskService
{
    public class ChashDeskService : IChashDeskService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public ChashDeskService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public long GetYeasterDayChash_BeforeTodayDataSaved()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var model = DbConnection.QueryAsync<CashDeskClose>("ChashDeskStoreProcedure", param: new { @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).Result.Single();
                    return model.AmountCashMoney;
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public long GetYeasterDayChash_AfterTodayDataSaved()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var model = DbConnection.QueryAsync<CashDeskClose>("ChashDeskStoreProcedure",param:new{ @Number_Of_Query = 7} ,commandType: CommandType.StoredProcedure).Result.ToList();
                    return model.Skip(1).Sum(e => e.AmountCashMoney);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
