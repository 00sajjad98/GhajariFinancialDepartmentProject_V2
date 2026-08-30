using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices
{
    public interface ICustomerCreditorOrDebtorService
    {
        Task<PersonalityFactorInternal> CreateCustomerCreditorOrDebtor(PersonalityFactorInternal  personalityFactorInternal,string peykId,string peykSettlementId,string personalId);
    }
}
