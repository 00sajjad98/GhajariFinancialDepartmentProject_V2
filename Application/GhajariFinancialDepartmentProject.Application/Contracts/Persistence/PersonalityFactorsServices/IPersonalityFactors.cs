using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices
{
    public interface IPersonalityFactors
    {
        Task<List<PersonalityFatctors>> GetPersonalityFatctorsAsync(DateTime date);
    }
}
