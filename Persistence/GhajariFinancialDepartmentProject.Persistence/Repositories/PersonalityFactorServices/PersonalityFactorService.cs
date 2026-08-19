using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PersonalityFactorServices
{
    public class PersonalityFactorService : IPersonalityFactors
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public PersonalityFactorService(IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task<List<PersonalityFatctors>> GetPersonalityFatctorsAsync(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<PersonalityFatctors>("PersonalityFactorsStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = date.Date}, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
