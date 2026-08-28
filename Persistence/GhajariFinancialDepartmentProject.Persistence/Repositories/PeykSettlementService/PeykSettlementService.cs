using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykSettlementService
{
    public class PeykSettlementService : IPeykSettlementService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly IDapperGenericRepository<Peyk> _peykDapperGenericRepository;
        private readonly IOrdersFromPiazService _ordersFromPiazService;
        private readonly IPeykSettlementServiceInfra _peykSettlementServiceInfra;

        public PeykSettlementService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<Peyk> peykDapperGenericRepository, IOrdersFromPiazService ordersFromPiazService, IPeykSettlementServiceInfra peykSettlementServiceInfra)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _peykDapperGenericRepository = peykDapperGenericRepository;
            _ordersFromPiazService = ordersFromPiazService;
            _peykSettlementServiceInfra = peykSettlementServiceInfra;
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
        public async Task<ShowPeykSettlementForCreateDto> ShowPeykSettlementForThisPeyk(string peykId, DateTime peykSettlementDate)
        {
            Peyk peyk = await _peykDapperGenericRepository.GetEntityByIdAsync<Peyk>("PeykStoreProcedure", peykId);
            List<PiazShops> OrdersForThisPeyk =
                await _ordersFromPiazService.GetAllOrdersForThisDateFromPiazShopsWithPeykId(peyk.SepidzId.ToString(), peykSettlementDate.Date.ToString());
            return await _peykSettlementServiceInfra.CreateDto(OrdersForThisPeyk, peyk, peykSettlementDate);
        }
    }
}
