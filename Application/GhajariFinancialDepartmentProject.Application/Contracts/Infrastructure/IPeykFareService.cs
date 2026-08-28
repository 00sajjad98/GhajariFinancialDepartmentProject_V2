using GhajariFinancialDepartmentProject.Domain.DTOs.PeykFare;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IPeykFareService
    {
        long TotalPeykFares(List<PeykSettlement> peykSettlements);
        List<PeykFareDto> CreateListOfPeykFare(List<PeykSettlement> peykSettlements,List<Peyk> peyk,List<PiazShops> shops);

    }
}
