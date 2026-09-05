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
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtPaymentServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtReciveServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.PayOrReciveMoney;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykDebtPayment;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykDebtRecive;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykSettlementService
{
    public class PeykSettlementService : IPeykSettlementService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly IDapperGenericRepository<Peyk> _peykDapperGenericRepository;
        private readonly IOrdersFromPiazService _ordersFromPiazService;
        private readonly IPeykSettlementServiceInfra _peykSettlementServiceInfra;
        private readonly IPersonalityFactors _personalityFactors;
        private readonly IPeykDebtPaymentService _peykDebtPaymentService;
        private readonly IPayOrReciveMoneyService _payOrReciveMoneyService;
        private readonly IPeykDebtReciveService _peykDebtReciveService;
        private readonly ICustomerCreditorOrDebtorService _customerCreditorOrDebtorService;

        public PeykSettlementService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<Peyk> peykDapperGenericRepository, IOrdersFromPiazService ordersFromPiazService, IPeykSettlementServiceInfra peykSettlementServiceInfra, IPersonalityFactors personalityFactors,
            IPeykDebtPaymentService peykDebtPaymentService, IPayOrReciveMoneyService payOrReciveMoneyService, IPeykDebtReciveService peykDebtReciveService,
            ICustomerCreditorOrDebtorService customerCreditorOrDebtorService)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _peykDapperGenericRepository = peykDapperGenericRepository;
            _ordersFromPiazService = ordersFromPiazService;
            _peykSettlementServiceInfra = peykSettlementServiceInfra;
            _personalityFactors = personalityFactors;
            _peykDebtPaymentService = peykDebtPaymentService;
            _payOrReciveMoneyService = payOrReciveMoneyService;
            _peykDebtReciveService = peykDebtReciveService;
            _customerCreditorOrDebtorService = customerCreditorOrDebtorService;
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
        public async Task<FinalPeykSettlementDto> InsertFinalPeykSettlementToDbAsnyc(FinalPeykSettlementDto finalPeykSettlementDto, DateTime peykSettlementDate)
        {
            Peyk peyk = await _peykDapperGenericRepository.GetEntityByIdAsync<Peyk>("PeykStoreProcedure", finalPeykSettlementDto.PeykId);
            List<PiazShops> OrdersForThisPeyk =
                await _ordersFromPiazService.GetAllOrdersForThisDateFromPiazShopsWithPeykId(peyk.SepidzId.ToString(), DateTime.Now.Date.ToString());
            string peykSettlementId = Guid.NewGuid().ToString();

            if (finalPeykSettlementDto.PersonalityFactor.Any())
            {
                List<PersonalityFactorInternal> personalityFactors = await _personalityFactors.CreatePersonalityFactorDto(finalPeykSettlementDto.PersonalityFactor, OrdersForThisPeyk, peyk.Id, peykSettlementId);
            }

            if (finalPeykSettlementDto.PeykDebtPayment != "0")
            {
                await _peykDebtPaymentService.CreatePeykDebtPayment(new PeykDebtPaymentDto()
                {
                    PeykName = peyk.Name,
                    PeykId = peyk.Id,
                    AmountPayment = finalPeykSettlementDto.PeykDebtPayment
                });

                await _payOrReciveMoneyService.CreatePayMoney(new PayOrReciveMoneyDto()
                {
                    AmountMoney = finalPeykSettlementDto.PeykDebtPayment,
                    Description = $"پرداخت بدهی به آقای {peyk.Name}",
                    IsCashe = "",
                    PeykId = peyk.Id,
                });
            }

            if (finalPeykSettlementDto.PeykDebtRecive != "0")
            {
                await _peykDebtReciveService.CreatePeykDebtRecive(new PeykDebtReciveDto()
                {
                    PeykName = peyk.Name,
                    PeykId = peyk.Id,
                    AmountPayment = finalPeykSettlementDto.PeykDebtRecive
                });

                await _payOrReciveMoneyService.CreateReciveMoney(new PayOrReciveMoneyDto()
                {
                    AmountMoney = finalPeykSettlementDto.PeykDebtPayment,
                    Description = $"دریافت بدهی از آقای {peyk.Name}",
                    IsCashe = "",
                    PeykId = peyk.Id,
                });
            }

            if (finalPeykSettlementDto.CustomerCreditors.Any())
            {
                await _customerCreditorOrDebtorService.CreateCustomerCreditor(finalPeykSettlementDto.CustomerCreditors, peyk.Id, peykSettlementId);
            }

            if (finalPeykSettlementDto.CustomerDebts.Any())
            {
                await _customerCreditorOrDebtorService.CreateCustomerDebtor(finalPeykSettlementDto.CustomerDebts, peyk.Id, peykSettlementId);
            }

            return finalPeykSettlementDto;
        }
    }
}
