using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtReciveService
{
    public interface ICustomerDebtReciveService
    {
        Task<CustomerDebtRecive> FindCustomerDebtReciveByDepositId(string depositId);
        Task CreateCustomerDebtRecive(Deposit2toSamanBankDto deposit2ToSamanBankDto);
        Task EditCustomerDebtRecive(Deposit2toSamanBankDto deposit2ToSamanBankDto);
        Task<List<CustomerDebtRecive>> GetCustomerDebtReciveForThisDate(DateTime date);
        Task CreateCustomerDebtReciveFromPeykSettlement(ReciveMoneyInternal dto, string peykId, string peykSettlementId);
        Task UpdateCustomerDebtReciveFromPeykSettlement(ReciveMoneyInternal dto, string peykId, string peykSettlementId);
    }
}
