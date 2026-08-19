using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit
{
    public interface IDepositService
    {
        Task<List<DepositPayment>> GetAllTodaysDepositToSamanBank();
        Task<List<DepositPayment2>> GetAllTodaysDeposit2SamanBank();
    }
}
