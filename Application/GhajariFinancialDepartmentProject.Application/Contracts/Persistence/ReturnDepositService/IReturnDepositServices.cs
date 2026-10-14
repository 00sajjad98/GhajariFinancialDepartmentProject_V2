using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ReturnDepositService
{
    public interface IReturnDepositServices
    {
        Task CreateReturnDeposit(List<ReturnDepositInternal> dto, string peykId, string peykSettlementId);
        Task UpdateReturnDeposit(List<ReturnDepositInternal> dto, string peykId, string peykSettlementId);
    }
}
