using GhajariFinancialDepartmentProject.Domain.DTOs.AdadAval;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IAdadAvalServiceInfra
    {
        List<PiazShops> NotPeykCodeForFactors(List<PiazShops> shops);
        List<PiazShops> GetSnappFoodFactors(List<PiazShops> shops);
        long CalculateSnappFoodWithoutTax(List<PiazShops> shops);

    }
}
