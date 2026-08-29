using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.ImportantOrders;
using GhajariFinancialDepartmentProject.Domain.DTOs.NotCounted;
using GhajariFinancialDepartmentProject.Domain.DTOs.OnlineSales;
using GhajariFinancialDepartmentProject.Domain.DTOs.Order;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariSite;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;
using System.Text.RegularExpressions;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.SetPersonalityFactorServices;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.PeykSettlementServices
{
    public class PeykSettlementServiceInfra : IPeykSettlementServiceInfra
    {
        private readonly IDeliverersService _deliverersService;
        private readonly ISetPersonalityFactorService _personalityFactorService;
        public PeykSettlementServiceInfra(IDeliverersService deliverersService, ISetPersonalityFactorService personalityFactorService)
        {
            _deliverersService = deliverersService;
            _personalityFactorService = personalityFactorService;
        }

        public async Task<ShowPeykSettlementForCreateDto> CreateDto(List<PiazShops> orders, Peyk peyk, DateTime peykSettlementDate)
        {
            ShowPeykSettlementForCreateDto dto = new ShowPeykSettlementForCreateDto()
            {
                OrderDto = await CreateOrderDto(orders),
                OnlinePeyments = CreateOnlineOrderDtos(orders),
                VariziPeyments = CreateDepositForPeykSettlementDtos(orders),
                NotCounted = CreateNotCountedDtos(orders),
                Importants = CreateImportantOrderDtos(orders),
                AmountFare = await AmountFarePeyk(peyk.SepidzId, peykSettlementDate),
                PeykName = peyk.Name,
                PeykId = peyk.Id,
            };
            return dto;
        }

        private async Task<List<OrderDto>> CreateOrderDto(List<PiazShops> orders)
        {
            List<OrderDto> dto = new List<OrderDto>();
            foreach (PiazShops item in orders)
            {
                dto.Add(new OrderDto
                {
                    Code = item.DelivererID.ToString(),
                    Name = item.FullName,
                    Num = item.ShopCode,
                    Price = Convert.ToInt64(item.RoundedWithDeliveryPrice),
                    Address = item.FullAddress,
                    IsDebt = item.Debtor,
                    IsPersonality = ((_personalityFactorService.FindThisCustomer(item.UserId.ToString()).Result == null) ? false: true),
                    Toz = item.Description
                });
            }

            return dto;
        }
        private List<OnlineOrderDto> CreateOnlineOrderDtos(List<PiazShops> shops)
        {
            List<OnlineOrderDto> orders = new List<OnlineOrderDto>();
            foreach (PiazShops piazShop in shops.Where(e => e.ShopType == 0 && e.OnlinePay).ToList())
            {
                orders.Add(new OnlineOrderDto()
                {
                    AmountPayment = piazShop.RoundedWithDeliveryPrice,
                    CustomerId = piazShop.UserId.ToString(),
                    CustomerName = piazShop.FullName,
                    SepidzId = piazShop.ShopCode
                });
            }

            return orders;
        }
        private List<DepositForPeykSettlementDto> CreateDepositForPeykSettlementDtos(List<PiazShops> shops)
        {
            List<DepositForPeykSettlementDto> depositForPeykSettlementDtos = new List<DepositForPeykSettlementDto>();
            foreach (PiazShops item in shops.Where(e => e.Description.Contains("واریز") || e.Description.Contains("واريز")).ToList())
            {
                if (item.Description.Contains(")") && item.Description.Contains("("))
                {
                    MatchCollection mathch = Regex.Matches(item.Description.ToString(), @"\((\d+)\)");
                    string newprice = mathch[0].ToString().Replace("(", "").Replace(")", "");

                    depositForPeykSettlementDtos.Add(new DepositForPeykSettlementDto
                    {
                        SepidzId = item.ShopCode,
                        CustomerId = item.UserId.ToString(),
                        AmountPayment = item.RoundedWithDeliveryPrice,
                        CustomerName = item.FullName,
                        ChangeAmountPayment = Convert.ToInt64(newprice)
                    });
                }
                else
                {
                    depositForPeykSettlementDtos.Add(new DepositForPeykSettlementDto
                    {
                        SepidzId = item.ShopCode,
                        CustomerId = item.UserId.ToString(),
                        AmountPayment = item.RoundedWithDeliveryPrice,
                        CustomerName = item.FullName,
                        ChangeAmountPayment = 0
                    });
                }
            }

            return depositForPeykSettlementDtos;
        }
        private List<NotCountedForPeykSetllementDto> CreateNotCountedDtos(List<PiazShops> shops)
        {
            List<NotCountedForPeykSetllementDto> notCountedDtos = new List<NotCountedForPeykSetllementDto>();
            foreach (var item in shops.Where(e => e.Description.Contains("روز بعد") || e.Description.Contains("روزبعد")).ToList())
            {
                notCountedDtos.Add(new NotCountedForPeykSetllementDto
                {
                    SepidzId = item.ShopCode,
                    CustomerId = item.UserId.ToString(),
                    AmountPayment = item.RoundedWithDeliveryPrice,
                    CustomerName = item.FullName,
                    Toz = item.Description
                });
            }

            return notCountedDtos;
        }
        private List<ImportantOrderDto> CreateImportantOrderDtos(List<PiazShops> shops)
        {
            List<ImportantOrderDto> importantOrderDtos = new List<ImportantOrderDto>();
            foreach (var item in shops.Where(e => e.Description.Contains("*")).ToList())
            {
                importantOrderDtos.Add(new ImportantOrderDto
                {
                    SepidzId = item.ShopCode,
                    CustomerId = item.UserId.ToString(),
                    AmountPayment = item.RoundedWithDeliveryPrice,
                    CustomerName = item.FullName,
                    Toz = item.Description
                });
            }
            return importantOrderDtos;

        }
        private async Task<long> AmountFarePeyk(int peykId, DateTime peykSettlementDate)
        {
            DelivererInDates AmountFarePeyk = await _deliverersService.AmountFarePeyk(peykId, peykSettlementDate);
            return AmountFarePeyk.OwnCost * 10;
        }

    }
}
