using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.OnlineSales;
using GhajariFinancialDepartmentProject.Domain.DTOs.PersonalityFactors;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykFare;
using GhajariFinancialDepartmentProject.Domain.DTOs.POSMachine;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Domain.DTOs.AdadAval
{
    public class AdadAvalDto
    {
        public string AdadAvalId { get; set; }
        public long TotalSalesFromSepidz { get; set; }
        public long TotalSalesFromSnappFood { get; set; }
        public long TotalSalesFromGhajariWebSite { get; set; }
        public long TotalPeykFare { get; set; }
        public long TotalSamanBankRecived { get; set; }
        public long ReceptionPOS { get; set; }
        public long HozoriPOS { get; set; }
        public long TotalPeykPOS { get; set; }
        public long TotalNotCouned { get; set; }
        public long FirstPersonalityFactor { get; set; }
        public long SecondPersonalityFactor { get; set; }
        public long Result { get; set; }
        public List<POSMachineDto> PosMachineDtos { get; set; }
        public List<OnlineSalesDto> OnlineSalesDtos { get; set; }
        public List<PeykFareDto> PeykFareDtos { get; set; }
        public List<PersonalityFactorsDto> PersonalityFactorsDtos { get; set; }
        public List<DepositToSamanBankDto> DepositToSamanBankDtos { get; set; }
        public List<PiazShops> NotPeykCodeFactors { get; set; }
        public List<PiazShops> SnappFoodFactors { get; set; }
        public long TotalSnappFoodWithoutTax { get; set; }

    }
}
