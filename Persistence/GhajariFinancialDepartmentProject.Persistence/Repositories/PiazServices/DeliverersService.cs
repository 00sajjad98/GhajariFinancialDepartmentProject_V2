using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariSite;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PiazServices
{
    public class DeliverersService:IDeliverersService
    {
        private readonly IOptions<ConnectionStringModelForIOC> _options;
        private IDbConnection DbConnection { get; set; }
        public DeliverersService(IOptions<ConnectionStringModelForIOC> options)
        {
            _options=options;
        }

        public async Task<List<PiazDelivers>> GetAllDeliverersAsync()
        {
            try
            {
                using (DbConnection = new SqlConnection(_options.Value.PiazConnection))
                {
                    return DbConnection.QueryAsync<PiazDelivers>(sql: "select * from Deliverers", commandType: CommandType.Text).Result.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<DelivererInDates> AmountFarePeyk(int piazDelivererId,DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_options.Value.PiazConnection))
                {
                    return DbConnection.QueryAsync<DelivererInDates>(sql: $"Select *  FROM DelivererInDates WHERE DelivererID = {piazDelivererId} AND DateTime = '{date}' ", commandType: CommandType.Text).Result.Single();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
