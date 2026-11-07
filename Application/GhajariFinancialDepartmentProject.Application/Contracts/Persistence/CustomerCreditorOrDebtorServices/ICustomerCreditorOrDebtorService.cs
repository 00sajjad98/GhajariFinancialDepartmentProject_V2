using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices
{
    public interface ICustomerCreditorOrDebtorService
    {
        Task<PersonalityFactorInternal> CreateCustomerCreditorOrDebtor(PersonalityFactorInternal  personalityFactorInternal,string peykId,string peykSettlementId,string personalId);
        Task<PersonalityFactorInternal> UpdateCustomerCreditorOrDebtor(PersonalityFactorInternal  personalityFactorInternal,string peykId,string peykSettlementId,string personalId);
        Task CreateCustomerCreditor(List<CustomerCreditorInternal> dtos , string peykId,string peykSettlementId);
        Task UpdateCustomerCreditor(List<CustomerCreditorInternal> dtos , string peykId,string peykSettlementId);
        Task CreateCustomerDebtor(List<CustomerDebtInternal> dtos , string peykId,string peykSettlementId);
        Task UpdateCustomerDebtor(List<CustomerDebtInternal> dtos , string peykId,string peykSettlementId);
        Task<CustomerCreditorOrDebtor> FindCustomerCreditorOrDebtorByPersonalityFactorId(string personalityFactorId, string peykId, string peyksettlementId);
        Task<List<CustomerCreditorOrDebtor>> GetAllCustomerCreditorOrDebtorForThisDate(DateTime date);
    }
}
