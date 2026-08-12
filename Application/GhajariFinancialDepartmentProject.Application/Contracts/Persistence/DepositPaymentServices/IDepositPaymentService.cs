using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DepositPaymentServices
{
    public interface IDepositPaymentService
    {
        Task<List<DepositPayment>> GetAllDepositForToday();
    }
}
