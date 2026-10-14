using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService
{
    public interface IPeykSettlementService
    {
        Task<bool> IsSettlement(string peykId);
        Task<PeykSettlement> PeykSettlement(string peykId);
        Task<List<CustomerDebtPayment>> CustomerDebtPayment(string peykId, string dateCreated);
        Task<List<CustomerDebtRecive>> CustomerDebtReciveStoreProcedure(string peykId, string dateCreated);
        Task<List<PeykSettlement>> PeykSettlementForToday();
        Task<ShowPeykSettlementForCreateDto> ShowPeykSettlementForThisPeyk(string peykId,DateTime peykSettlementDate);
        Task<FinalPeykSettlementDto> InsertFinalPeykSettlementToDbAsnyc(FinalPeykSettlementDto finalPeykSettlementDto , DateTime peykSettlementDate);
        Task<FinalPeykSettlementDto> UpdateFinalPeykSettlementToDbAsnyc(FinalPeykSettlementDto finalPeykSettlementDto , DateTime peykSettlementDate);

    }
}
