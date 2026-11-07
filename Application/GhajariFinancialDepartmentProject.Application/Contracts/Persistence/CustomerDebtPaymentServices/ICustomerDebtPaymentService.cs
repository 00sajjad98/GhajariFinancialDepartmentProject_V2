using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtPaymentServices
{
    public interface ICustomerDebtPaymentService
    {
        Task CreateCustomerDebtPayment(PayMoneyInternal dto, string peykId, string peykSettlementId);
        Task UpdateCustomerDebtPayment(PayMoneyInternal dto,string peykId,string peykSettlementId);
        Task<List<CustomerDebtPayment>> GetAllCustomerDebtPaymentForThisDate(DateTime date);
    }
}
