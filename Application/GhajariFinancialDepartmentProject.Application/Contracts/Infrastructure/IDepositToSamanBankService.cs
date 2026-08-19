using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IDepositToSamanBankService
    {
        Task<List<DepositPayment>> GetTodayDepositToSamanBank();
        Task<List<DepositPayment2>> GetTodayDeposit2SamanBank();
        Task<List<DepositToSamanBankDto>> CreateDepositToSamanBankDto(List<Peyk> peyks);
        long TotalDepositToSamanBank(List<DepositToSamanBankDto> depositToSamanBankDtos);
    }
}
