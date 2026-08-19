using GhajariFinancialDepartmentProject.Domain.DTOs.POSMachine;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IPOSMachineService
    {
        long TotalPeykPoses(List<PeykSettlement> peykSettlements);
        List<POSMachineDto> createdPosMachineDto(List<PeykSettlement> peykSettlements,List<Peyk> peyks);
    }
}
