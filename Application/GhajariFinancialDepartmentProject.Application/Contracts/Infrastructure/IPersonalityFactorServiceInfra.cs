using GhajariFinancialDepartmentProject.Domain.DTOs.PersonalityFactors;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IPersonalityFactorServiceInfra
    {
        long TotalPersonalityFactor(List<PersonalityFatctors> personalityFatctors);
        List<PersonalityFactorsDto> CreatePersonalityFactorsDto(List<PersonalityFatctors> personalityFatctorsListDto , List<Peyk> peyks);
    }
}
