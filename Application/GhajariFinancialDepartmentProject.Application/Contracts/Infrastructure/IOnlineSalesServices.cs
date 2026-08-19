using GhajariFinancialDepartmentProject.Domain.DTOs.OnlineSales;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IOnlineSalesServices
    {
        long TotalOnlineSales(List<PiazShops> shops);
        List<OnlineSalesDto> CreateOnlineSalesDto(List<PiazShops> shops);
    }
}
