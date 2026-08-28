using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IPeykSettlementServiceInfra
    {
       Task<ShowPeykSettlementForCreateDto> CreateDto(List<PiazShops> orders,Peyk peyk,DateTime peykSettlementDate);
    }
}
