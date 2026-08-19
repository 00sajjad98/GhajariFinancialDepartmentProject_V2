using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Domain.DTOs.POSMachine;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.POSMachinesSerivces
{
    public class POSMachineServices : IPOSMachineService
    {
        public List<POSMachineDto> createdPosMachineDto(List<PeykSettlement> peykSettlements , List<Peyk> peyks)
        {
            List<POSMachineDto> posMachineView = new List<POSMachineDto>();
            foreach (var peykSettlement in peykSettlements)
            {
                posMachineView.Add(new POSMachineDto()
                {
                    PeykSettlementId = peykSettlement.Id,
                    AmountPOS = peykSettlement.TotalPOSMachine.ToString("#,0"),
                    PeykName = peyks.Where(e => e.Id == peykSettlement.PeykId).Single().Name,
                });
            }

            return posMachineView;
        }

        public long TotalPeykPoses(List<PeykSettlement> peykSettlements) => peykSettlements.Sum(e => e.TotalPOSMachine);
    }
}
