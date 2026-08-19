using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Domain.DTOs.OnlineSales;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.OnlineSalesServices
{
    public class OnlineSalesService : IOnlineSalesServices
    {
        public long TotalOnlineSales(List<PiazShops> shops) => shops.Where(e => e.ShopType == 0 && e.OnlinePay).Sum(e => e.RoundedWithDeliveryPrice);

        public List<OnlineSalesDto> CreateOnlineSalesDto(List<PiazShops> shops)
        {
            List<OnlineSalesDto> online = new List<OnlineSalesDto>();
            foreach (var onlineSale in shops.Where(e => e.ShopType == 0 && e.OnlinePay).ToList())
            {
                online.Add(new OnlineSalesDto()
                {
                    Amount = onlineSale.RoundedWithDeliveryPrice,
                    Code = onlineSale.ShopID.ToString(),
                    CustomerName = onlineSale.FullName,
                    PeykName = onlineSale.DelivererName
                });
            }

            return online;
        }
    }
}
