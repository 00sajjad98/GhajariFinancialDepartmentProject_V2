using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtorOrCreditorServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtorOrCreditorServices
{
    public class PeykDebtorOrCreditor : IPeykDebtorOrCreditor
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public PeykDebtorOrCreditor(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task InsertEntity(string storeProcedureName, object parameter)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    await DbConnection.ExecuteAsync(storeProcedureName, param: parameter, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
