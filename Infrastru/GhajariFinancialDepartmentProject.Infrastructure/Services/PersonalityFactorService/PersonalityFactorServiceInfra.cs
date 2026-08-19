using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PersonalityFactorsServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.PersonalityFactors;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.PersonalityFactorService
{
    public class PersonalityFactorServiceInfra : IPersonalityFactorServiceInfra
    {
        public long TotalPersonalityFactor(List<PersonalityFatctors> personalityFatctors) => personalityFatctors.Sum(e => e.Price);


        public List<PersonalityFactorsDto> CreatePersonalityFactorsDto(List<PersonalityFatctors> personalityFatctorsListDto,List<Peyk> peyks)
        {
            List<PersonalityFactorsDto> personalityFatctors = new List<PersonalityFactorsDto>();

            if (personalityFatctorsListDto is not null && personalityFatctorsListDto.Any())
            {
                foreach (var personalityFatctor in personalityFatctorsListDto.Where(e => e.FirstExtraProperty == 1.ToString() || e.CustomerId == "39114" || e.CustomerId == "54193").ToList())
                {
                    personalityFatctors.Add(new PersonalityFactorsDto()
                    {
                        Price = Convert.ToInt64(personalityFatctor.Price),
                        CustomerName = personalityFatctor.CustomerName,
                        SepidzId = personalityFatctor.SepidzId.ToString(),
                        PeykName = peyks.Single(e => e.Id == personalityFatctor.PeykId).Name
                    });
                }
            }

            return personalityFatctors.OrderBy(e=>e.SepidzId).ToList();
        }

    }
}