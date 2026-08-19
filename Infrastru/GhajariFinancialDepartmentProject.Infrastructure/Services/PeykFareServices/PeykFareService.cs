using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykFare;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.PeykFareServices
{
    public class PeykFareService : IPeykFareService
    {
        public long TotalPeykFares(List<PeykSettlement> peykSettlements) => peykSettlements.Sum(e => e.AmountFare);

        public List<PeykFareDto> CreateListOfPeykFare(List<PeykSettlement> peykSettlements, List<Peyk> peyks, List<PiazShops> shops)
        {
            List<PeykFareDto> listOfPeykFareDto = new List<PeykFareDto>();

            foreach (PeykSettlement peykSettlement in peykSettlements)
            {
                var findPeyk = peyks.Where(e => e.Id == peykSettlement.PeykId).Single();
                var name = shops.First(e => e.DelivererID.ToString() == findPeyk.SepidzId.ToString());
                listOfPeykFareDto.Add(new PeykFareDto()
                {
                    PeykName = name.DelivererName,
                    Fare = peykSettlement.AmountFare
                });
            }
            return listOfPeykFareDto;
        }
    }
}
