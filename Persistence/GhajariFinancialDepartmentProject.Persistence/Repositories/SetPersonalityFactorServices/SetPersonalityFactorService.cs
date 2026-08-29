using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.SetPersonalityFactorServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.SetPersonalityFactorServices
{
    public class SetPersonalityFactorService : ISetPersonalityFactorService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public SetPersonalityFactorService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }
        public async Task<SetPersonalityFactor> FindThisCustomer(string customerId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                   return DbConnection.QueryAsync<SetPersonalityFactor>("SetPersonalityFactorStoreProcedure", param: new { @Number_Of_Query = 6}, commandType: CommandType.StoredProcedure).Result.Single();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
