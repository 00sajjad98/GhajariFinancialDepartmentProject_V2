using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CashDeskService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtPaymentServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtReciveService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DepositPaymentServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DescriptionOfCashDeskServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.KadriServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.TodayCashServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.CashDesk;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Globalization;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.ChashDeskService
{
    public class ChashDeskService : IChashDeskService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly string _ghajariSiteConnection;
        private readonly IDescriptionOfCashDeskServices _descriptionOfCashDeskServices;
        private readonly IOrdersFromPiazService _ordersFromPiazService;
        private readonly ITodayCashServices _todayCashServices;
        private readonly IAdadAvalService _adadAvalService;
        private readonly IPeykSettlementService _peykSettlementService;
        private readonly IKadriService _kadriService;
        private readonly IDepositPaymentService _depositPaymentService;
        private readonly IPayOrReciveMoneyService _payOrReciveMoneyService;
        private readonly IDateTimeConverterService _dateTimeConverterService;
        private readonly ICustomerDebtPaymentService _customerDebtPayment;
        private readonly ICustomerDebtReciveService _customerDebtReciveService;
        private readonly ICustomerCreditorOrDebtorService _customerCreditorOrDebtorService;
        private readonly IDepositToSamanBankService _depositToSamanBankService;

        public ChashDeskService(IOptions<ConnectionStringModelForIOC> connectionString, IDescriptionOfCashDeskServices descriptionOfCashDeskServices, IOrdersFromPiazService ordersFromPiazService, ITodayCashServices todayCashServices, IAdadAvalService adadAvalService, IPeykSettlementService peykSettlementService, IKadriService kadriService, IDepositPaymentService depositPaymentService, IPayOrReciveMoneyService payOrReciveMoneyService, IDateTimeConverterService dateTimeConverterService, ICustomerDebtPaymentService customerDebtPayment, ICustomerDebtReciveService customerDebtReciveService, ICustomerCreditorOrDebtorService customerCreditorOrDebtorService, IDepositToSamanBankService depositToSamanBankService)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _ghajariSiteConnection = connectionString.Value.GhajariSiteConnection;
            _descriptionOfCashDeskServices = descriptionOfCashDeskServices;
            _ordersFromPiazService = ordersFromPiazService;
            _todayCashServices = todayCashServices;
            _adadAvalService = adadAvalService;
            _peykSettlementService = peykSettlementService;
            _kadriService = kadriService;
            _depositPaymentService = depositPaymentService;
            _payOrReciveMoneyService = payOrReciveMoneyService;
            _dateTimeConverterService = dateTimeConverterService;
            _customerDebtPayment = customerDebtPayment;
            _customerDebtReciveService = customerDebtReciveService;
            _customerCreditorOrDebtorService = customerCreditorOrDebtorService;
            _depositToSamanBankService = depositToSamanBankService;
        }

        public long GetYeasterDayChash_BeforeTodayDataSaved()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var model = DbConnection.QueryAsync<CashDeskClose>("ChashDeskStoreProcedure", param: new { @Number_Of_Query = 6 }, commandType: CommandType.StoredProcedure).Result.Single();
                    return model.AmountCashMoney;
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
        public long GetYeasterDayChash_AfterTodayDataSaved()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var model = DbConnection.QueryAsync<CashDeskClose>("ChashDeskStoreProcedure", param: new { @Number_Of_Query = 7 }, commandType: CommandType.StoredProcedure).Result.ToList();
                    return model.Skip(1).Sum(e => e.AmountCashMoney);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
        public async Task<ShowCashDeskDTO> CalculateTodayCashDesk(DateTime date)
        {
            string[] persianDate = _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now).Split("/");
            AdadAval adadAval = await _adadAvalService.GetAdadAvalForToday();

            ShowCashDeskDTO dto = new ShowCashDeskDTO();
            dto.DescriptionOfCashDesks = await _descriptionOfCashDeskServices.GetAllDecriptionsForThisTime(date);
            dto.PiazShopsList = await _ordersFromPiazService.GetAllOrdersForThisDateFromPiazShops(date.ToString());
            dto.SnappFoodCash = dto.PiazShopsList.Where(e => e.ShopType == 3).Sum(e => e.DeliveryPrice);
            dto.SnappFoodCashFare = dto.PiazShopsList.Where(e => e.ShopType == 3).Sum(e => e.RoundedWithDeliveryPrice) - dto.SnappFoodCash;
            dto.TodayCash = await _todayCashServices.GetTodayChashAsync(date);
            dto.ReceptionPos = adadAval.ReceptionPOS;
            dto.PeykSettlements = await _peykSettlementService.PeykSettlementForToday();
            dto.Kadris = await _kadriService.GetAllKadrisForThisDate(date);
            dto.AllDeposit = await _depositPaymentService.GetAllDepositForToday();
            dto.AllRecives = await _payOrReciveMoneyService.GetAllRecivesForToday();
            dto.AllPayment = await _payOrReciveMoneyService.GetAllPaysForToday();
            foreach (var VARIABLE in dto.AllDeposit.Where(e => !string.IsNullOrEmpty(e.FirstExtraProperty)).ToList())
            {
                dto.OldSaman += (VARIABLE.ThirdExtraProperty != "0") ? Convert.ToInt64(VARIABLE.ThirdExtraProperty) : VARIABLE.AmountPayment;
            }
            foreach (var VARIABLE in dto.AllDeposit.Where(e => !string.IsNullOrEmpty(e.SecondExtraProperty)).ToList())
            {
                dto.NewSaman += (VARIABLE.ThirdExtraProperty != "0") ? Convert.ToInt32(VARIABLE.ThirdExtraProperty) : VARIABLE.AmountPayment;
            }

            dto.Day = Convert.ToByte(persianDate[2]);
            dto.MonthName = DateTime.Now.ToString("MMMM", CultureInfo.CreateSpecificCulture("fa"));
            dto.Year = Convert.ToInt32(persianDate[0]);
            dto.Malyat = dto.PiazShopsList.Sum(e => e.VAT);
            dto.TotalSales = adadAval.TotalSalesFromSepidz;
            dto.AdadAvalResult = adadAval.Result;
            dto.SiteSales = adadAval.TotalSalesFromGhajariWebSite;
            dto.SnappFoodSales = adadAval.TotalSalesFromSnappFood;
            dto.YesterdayCash = GetYeasterDayChash_BeforeTodayDataSaved();
            dto.CustomerDebtPayment = await _customerDebtPayment.GetAllCustomerDebtPaymentForThisDate(date);
            dto.CustomerDebtRecive = await _customerDebtReciveService.GetCustomerDebtReciveForThisDate(date);
            dto.CustomerDebtorOrCreditor = await _customerCreditorOrDebtorService.GetAllCustomerCreditorOrDebtorForThisDate(date);
            dto.CustomerCreditor = dto.CustomerDebtorOrCreditor.Where(e => e.IsDebtor == false).ToList();
            dto.CustomerDebtor = dto.CustomerDebtorOrCreditor.Where(e => e.IsDebtor).ToList();
            dto.OldSaman += _depositToSamanBankService.GetTodayDeposit2SamanBank().Result.Sum(e => e.Amount);
            dto.SnappFoodCashFare = await SnappFoodFare();
            dto.CompanySales = CreateCompeniesSalesDto(dto.PiazShopsList);
            dto.PeykFare = dto.PeykSettlements;



            dto.Result = dto.YesterdayCash + dto.AllRecives.Sum(e => e.AmountMoney);
            dto.Result -= dto.AllPayment.Sum(e => e.AmountMoney);
            dto.Result += dto.Malyat;
            if (dto.Result == 0)
            {
                dto.Result = dto.AdadAvalResult;
            }

            dto.Result -= dto.TodayCash;
            dto.Result += dto.CustomerDebtRecive.Sum(e => e.AmountPayment);
            dto.Result += dto.CustomerCreditor.Sum(e => e.Amount);
            dto.Result -= dto.CustomerDebtPayment.Sum(e => e.AmountPayment);
            dto.Result -= dto.CustomerDebtor.Sum(e => e.Amount);
            return dto;
        }
        public async Task<long> SnappFoodFare()
        {
            long result = 0;
            using (var dbConnection = new SqlConnection(_ghajariSiteConnection))
            {
                var query = await dbConnection.QueryAsync<long>($"select Sum(SnappFoodCost) from DelivererInDates where CONVERT(date,DateTime) = '{DateTime.Now.Date}'");
                result = query.Sum();
            }

            return result * 10;
        }
        public List<CompeniesSalesViewModel> CreateCompeniesSalesDto(List<PiazShops> orders)
        {
            List<CompeniesSalesViewModel> model = new List<CompeniesSalesViewModel>();
            foreach (var item in orders.Where(e => e.UserId == 39114 || e.UserId == 54193 || e.UserId == 56883 || e.UserId == 60201 || e.UserId == 60202).ToList())
            {
                model.Add(new CompeniesSalesViewModel
                {
                    CompanyName = item.FullName,
                    CompanyCode = item.UserId.ToString(),
                    AmountSale = item.RoundedWithDeliveryPrice
                });
            }

            return model;
        }
    }
}
