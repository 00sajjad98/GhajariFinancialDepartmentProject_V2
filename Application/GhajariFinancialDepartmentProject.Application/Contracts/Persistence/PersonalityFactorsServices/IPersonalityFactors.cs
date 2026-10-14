using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices
{
    public interface IPersonalityFactors
    {
        Task<List<PersonalityFatctors>> GetPersonalityFatctorsAsync(DateTime date);
        Task<List<PersonalityFactorInternal>> CreatePersonalityFactorDto(List<PersonalityFactorInternal> dtos , List<PiazShops> orders,string peykId, string peykSettlemntId);
        Task<List<PersonalityFactorInternal>> UpdatePersonalityFactorDto(List<PersonalityFactorInternal> dtos , List<PiazShops> orders,string peykId, string peykSettlemntId);
    }
}
