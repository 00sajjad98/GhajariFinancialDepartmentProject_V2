using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit
{
    public interface IDepositService
    {
        Task<List<DepositPayment>> GetAllTodaysDepositToSamanBank();
        Task<List<DepositPayment2>> GetAllTodaysDeposit2SamanBank();
        Task CreateDeposit2Dto(Deposit2toSamanBankDto deposit2ToSamanBankDto);
        Task EditDeposit2Dto(Deposit2toSamanBankDto deposit2ToSamanBankDto);
        Task DeleteDeposit2Dto(Deposit2toSamanBankDto deposit2ToSamanBankDto);
        Task<DepositPayment2> ReturnDeposit2WithPersianDate(string id, List<CustomerDebtRecive> customerDebtRecives);
    }
}
