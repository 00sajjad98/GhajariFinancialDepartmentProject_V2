using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.IAdadAvalService
{
    public class AdadAvalServiceInfra : IAdadAvalServiceInfra
    {
        public List<PiazShops> NotPeykCodeForFactors(List<PiazShops> shops) => shops.Where(e => e.DelivererID == null && e.ShopType != 3).ToList();
        public List<PiazShops> GetSnappFoodFactors(List<PiazShops> shops) => shops.Where(e => e.ShopType == 3).ToList();
        public long CalculateSnappFoodWithoutTax(List<PiazShops> shops)
        {
            long totalSnappfoodFactor = shops.Where(e => e.ShopType == 3).Sum(e => e.RoundedWithDeliveryPrice);
            return totalSnappfoodFactor - ((totalSnappfoodFactor * 10) / 100);
        }
    }
}
