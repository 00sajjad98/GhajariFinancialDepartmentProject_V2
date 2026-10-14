using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ExtraDepositServices
{
    public interface IExtraDepositService
    {
        Task CreateExteraDeposit(List<ExtraDepositInternal> dtos);
        Task UpdateExteraDeposit(List<ExtraDepositInternal> dtos);
    }
}
