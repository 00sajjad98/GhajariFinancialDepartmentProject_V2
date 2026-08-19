using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.AdadAval;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.OnlineSales;
using GhajariFinancialDepartmentProject.Domain.DTOs.PersonalityFactors;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykFare;
using GhajariFinancialDepartmentProject.Domain.DTOs.POSMachine;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.AspNetCore.Mvc;

namespace GhajariFinancialDepartmentProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdadAvalController : ControllerBase
    {
        #region Constructor

        private readonly IOrdersFromPiazService _ordersFromPiazService;
        private readonly IDapperGenericRepository<Peyk> _peykDapperGenericRepository;
        private readonly IPeykSettlementService _peykSettlementService;
        private readonly IPOSMachineService _posMachineService;
        private readonly IOnlineSalesServices _onlineSalesServices;
        private readonly IPeykFareService _peykFareService;
        private readonly IDepositToSamanBankService _depositToSamanBankService;
        private readonly IPersonalityFactorServiceInfra _personalityFactorServiceInfra;
        private readonly IPersonalityFactors _personalityFactors;
        private readonly IAdadAvalService _adadAvalService;
        private readonly IAdadAvalServiceInfra _adadAvalServiceInfra;

        public AdadAvalController(IOrdersFromPiazService ordersFromPiazService, IDapperGenericRepository<Peyk> peykDapperGenericRepository, IPeykSettlementService peykSettlementService, IPOSMachineService posMachineService, IOnlineSalesServices onlineSalesServices, IPeykFareService peykFareService, IDepositToSamanBankService depositToSamanBankService, IPersonalityFactorServiceInfra personalityFactorServiceInfra, IPersonalityFactors personalityFactors, IAdadAvalService adadAvalService, IAdadAvalServiceInfra adadAvalServiceInfra)
        {
            _ordersFromPiazService = ordersFromPiazService;
            _peykDapperGenericRepository = peykDapperGenericRepository;
            _peykSettlementService = peykSettlementService;
            _posMachineService = posMachineService;
            _onlineSalesServices = onlineSalesServices;
            _peykFareService = peykFareService;
            _depositToSamanBankService = depositToSamanBankService;
            _personalityFactorServiceInfra = personalityFactorServiceInfra;
            _personalityFactors = personalityFactors;
            _adadAvalService = adadAvalService;
            _adadAvalServiceInfra = adadAvalServiceInfra;
        }

        #endregion

        #region [Http Get] Adad Aval Index

        [HttpGet("GetTodayAdadAval")]
        public async Task<IActionResult> GetTodayAdadAval()
        {
            #region Get Data

            #region List of peyks

            List<Peyk> peyks = await _peykDapperGenericRepository.GetAllEntitiesAsync<Peyk>("PeykStoreProcedure");

            #endregion

            #region List of peyk settlements

            List<PeykSettlement> peykSettlements = await _peykSettlementService.PeykSettlementForToday();

            #endregion

            #region All Factors for today

            var TodaysFactors =
                await _ordersFromPiazService.GetAllOrdersForThisDateFromPiazShops(DateTime.Now.Date.ToString()
                    .Replace("/", "-"));

            #endregion

            #region Get Total Sales without tax

            long TotalSalesWithoutTaxes =
                await _ordersFromPiazService.GetAllOrdersWithoutTaxForThisDateFromPiazShops(DateTime.Now.Date
                    .ToString().Replace("/", "-"));

            #endregion

            #region Get Data from POS Machines

            long TotalAllPosMachineAmount = _posMachineService.TotalPeykPoses(peykSettlements);

            #endregion

            #region Get Total Online Sales

            long TotalOnlineSales = _onlineSalesServices.TotalOnlineSales(TodaysFactors);

            #endregion

            #region Get Total Peyk Fares

            long totalPeykFares = _peykFareService.TotalPeykFares(peykSettlements);

            #endregion

            #endregion

            #region Create Pos machine DTO

            List<POSMachineDto> posMachineDtos = _posMachineService.createdPosMachineDto(peykSettlements, peyks);

            #endregion

            #region Create Online Sales DTO

            List<OnlineSalesDto> onlineSalesDto = _onlineSalesServices.CreateOnlineSalesDto(TodaysFactors);

            #endregion

            #region Create Total  Peyk Fare

            List<PeykFareDto> listOfPeykFareDto =
                _peykFareService.CreateListOfPeykFare(peykSettlements, peyks, TodaysFactors);

            #endregion

            #region Create Deposit DTO

            List<DepositToSamanBankDto> depositToSamanBankDto =
                await _depositToSamanBankService.CreateDepositToSamanBankDto(peyks);

            #endregion

            #region Total Deposit To Saman Bank

            long totalDepositToSamanBank =
                _depositToSamanBankService.TotalDepositToSamanBank(depositToSamanBankDto);

            #endregion

            #region Personality factors or not counted factors

            List<PersonalityFatctors> todayPersonalityFactors =
                await _personalityFactors.GetPersonalityFatctorsAsync(DateTime.Now);
            List<PersonalityFactorsDto> personalityFactorsDtos =
                _personalityFactorServiceInfra.CreatePersonalityFactorsDto(todayPersonalityFactors, peyks);
            long totalPersonalityFactors =
                _personalityFactorServiceInfra.TotalPersonalityFactor(todayPersonalityFactors);

            #endregion

            #region Adad Aval Dto

            AdadAval adadAval = await _adadAvalService.GetAdadAvalForToday();

            AdadAvalDto adadAvalDto = new AdadAvalDto()
            {
                AdadAvalId = ((adadAval is not null) ? adadAval.Id : ""),
                TotalSalesFromSepidz = TotalSalesWithoutTaxes,
                TotalSalesFromGhajariWebSite = TotalOnlineSales,
                TotalPeykFare = totalPeykFares,
                TotalNotCouned = totalPersonalityFactors,
                TotalSamanBankRecived = totalDepositToSamanBank,
                TotalPeykPOS = TotalAllPosMachineAmount,
                FirstPersonalityFactor = ((adadAval is not null) ? adadAval.FirstPersonalityFactor : 0),
                SecondPersonalityFactor = ((adadAval is not null) ? adadAval.SecondPersonalityFactor : 0),
                HozoriPOS = 0,
                ReceptionPOS = ((adadAval is not null) ? adadAval.ReceptionPOS : 0),
                TotalSalesFromSnappFood = ((adadAval is not null) ? adadAval.TotalSalesFromSnappFood : 0),
                Result = ((adadAval is not null) ? adadAval.Result : 0),
                DepositToSamanBankDtos = depositToSamanBankDto,
                NotPeykCodeFactors = _adadAvalServiceInfra.NotPeykCodeForFactors(TodaysFactors),
                OnlineSalesDtos = onlineSalesDto,
                PersonalityFactorsDtos = personalityFactorsDtos,
                PeykFareDtos = listOfPeykFareDto,
                PosMachineDtos = posMachineDtos,
                SnappFoodFactors = _adadAvalServiceInfra.GetSnappFoodFactors(TodaysFactors),
                TotalSnappFoodWithoutTax = _adadAvalServiceInfra.CalculateSnappFoodWithoutTax(TodaysFactors)
            };

            #endregion

            return StatusCode(200, adadAvalDto);
        }

        #endregion

        #region [Http post] Adad Aval

        [HttpPost("SaveAdadAval")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAdadAval(AdadAvalDto adadAvalDto)
        {
            if (!string.IsNullOrEmpty(adadAvalDto.AdadAvalId))
            {
                await _adadAvalService.UpdateAdadAval(adadAvalDto);
            }
            else
            {
                await _adadAvalService.InsertAdadAval(adadAvalDto);
            }

            return StatusCode(200);
        }

        #endregion
    }
}
