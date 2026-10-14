using GhajariFinancialDepartmentProject.Domain.DTOs.PeykDebtPayment;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtPaymentServices
{
    public interface IPeykDebtPaymentService
    {
        Task CreatePeykDebtPayment(PeykDebtPaymentDto dto);
        Task UpdatePeykDebtPayment(PeykDebtPaymentDto dto);
    }
}
