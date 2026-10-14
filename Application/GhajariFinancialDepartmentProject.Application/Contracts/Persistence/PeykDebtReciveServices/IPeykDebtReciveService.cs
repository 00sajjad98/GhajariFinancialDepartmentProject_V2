using GhajariFinancialDepartmentProject.Domain.DTOs.PeykDebtRecive;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtReciveServices
{
    public interface IPeykDebtReciveService
    {
        Task CreatePeykDebtRecive(PeykDebtReciveDto dto);
        Task UpdatePeykDebtRecive(PeykDebtReciveDto dto);
    }
}
