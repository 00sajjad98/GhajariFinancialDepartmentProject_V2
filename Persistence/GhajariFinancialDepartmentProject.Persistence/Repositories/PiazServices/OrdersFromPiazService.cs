using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PiazServices
{
    public class OrdersFromPiazService : IOrdersFromPiazService
    {
        private readonly IOptions<ConnectionStringModelForIOC> _options;
        private IDbConnection DbConnection { get; set; }

        public OrdersFromPiazService(IOptions<ConnectionStringModelForIOC> options)
        {
            _options = options;
        }

        public async Task<List<PiazShops>> GetAllOrdersForThisDateFromPiazShops(string date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_options.Value.PiazConnection))
                {
                    return DbConnection.QueryAsync<PiazShops>(sql: 
                        $"select * from Shops where CONVERT(DATE,OrderedDateTime) = {date}", commandType: CommandType.Text).Result.ToList();
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<PiazShops>> GetAllOrdersForThisDateFromPiazShopsWithPeykId(string peykId, string? date)
        {
            if (string.IsNullOrEmpty(date))
            {
                try
                {
                    using (DbConnection = new SqlConnection(_options.Value.PiazConnection))
                    {
                        return DbConnection.QueryAsync<PiazShops>(sql:
                            $"select * from Shops where DelivererID = {peykId}", commandType: CommandType.Text).Result.ToList();
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            else
            {
                try
                {
                    using (DbConnection = new SqlConnection(_options.Value.PiazConnection))
                    {
                        return DbConnection.QueryAsync<PiazShops>(sql:
                            $"select * from Shops where DelivererID = {peykId} and CONVERT(DATE,OrderedDateTime) = {date}",
                            commandType: CommandType.Text).Result.ToList();
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<long> GetAllOrdersWithoutTaxForThisDateFromPiazShops(string date)
        {
            try
            {
                List<PiazShops> shops =await GetAllOrdersForThisDateFromPiazShops(date);
                long totalSales = shops.Sum(e => e.RoundedWithDeliveryPrice);
                long totalTaxes = shops.Sum(e => e.VAT);
                return totalSales - totalTaxes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
