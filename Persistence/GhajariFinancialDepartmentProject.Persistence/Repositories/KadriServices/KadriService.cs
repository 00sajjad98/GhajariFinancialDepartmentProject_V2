using Dapper;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.KadriServices;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.KadriServices
{
    public class KadriService : IKadriService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public KadriService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<List<Kadri>> GetAllKadrisForThisCashDesk()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<Kadri>("KadriStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
