using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.SetPersonalityFactorServices
{
    public interface ISetPersonalityFactorService
    {
        Task<SetPersonalityFactor> FindThisCustomer(string customerId);
    }
}
