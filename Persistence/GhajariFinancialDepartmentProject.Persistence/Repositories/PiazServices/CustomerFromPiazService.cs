using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PiazServices
{
    public class CustomerFromPiazService : ICustomerFromPiazService
    {
        private readonly IOptions<ConnectionStringModelForIOC> _options;
        private IDbConnection DbConnection { get; set; }

        public CustomerFromPiazService(IOptions<ConnectionStringModelForIOC> options)
        {
            _options = options;
        }
        public async Task<List<PiazUsers>> GetAllNewCustomerForToday(string datetime)
        {
            try
            {
                using (DbConnection = new SqlConnection(_options.Value.PiazConnection))
                {
                    return DbConnection.QueryAsync<PiazUsers>(sql: $"select * from Users  where CONVERT(DATE,RegisteredDateTime) = {datetime}", commandType: CommandType.Text).Result.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
