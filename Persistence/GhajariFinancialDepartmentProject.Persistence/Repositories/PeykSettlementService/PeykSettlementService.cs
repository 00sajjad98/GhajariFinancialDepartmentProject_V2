using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykSettlementService
{
    public class PeykSettlementService : IPeykSettlementService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public PeykSettlementService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<bool> IsSettlement(string peykId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var result = DbConnection.QueryAsync<PeykSettlement>("PeykSettlementStoreProcedure", param: new { @PeykId = peykId, @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                    if (result is not null && result.Any())
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<PeykSettlement> PeykSettlement(string peykId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var result = DbConnection.QueryAsync<PeykSettlement>("PeykSettlementStoreProcedure", param: new { @PeykId = peykId, @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();

                    if (result is not null && result.Any())
                    {
                        foreach (var item in result)
                        {
                            return item;
                        }
                    }

                    return null;
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<CustomerDebtPayment>> CustomerDebtPayment(string peykId, string dateCreated)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {

                    return DbConnection.QueryAsync<CustomerDebtPayment>("CustomerDebtPaymentStoreProcedure", param: new { @PeykId = peykId, @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList(); ;
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<CustomerDebtRecive>> CustomerDebtReciveStoreProcedure(string peykId, string dateCreated)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var item = DbConnection.QueryAsync<CustomerDebtRecive>("CustomerDebtReciveStoreProcedure", param: new { @PeykId = peykId, @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList(); ;
                    return item;
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<PeykSettlement>> PeykSettlementForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var item = DbConnection.QueryAsync<PeykSettlement>("PeykSettlementStoreProcedure", param: new { @Number_Of_Query = 7, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                    return item;
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
