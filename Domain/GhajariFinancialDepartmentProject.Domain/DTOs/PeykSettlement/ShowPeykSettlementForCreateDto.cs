using GhajariFinancialDepartmentProject.Domain.DTOs.BuySomethingbByPeyk;
using GhajariFinancialDepartmentProject.Domain.DTOs.CustomerDebtPayment;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.ImportantOrders;
using GhajariFinancialDepartmentProject.Domain.DTOs.NotCounted;
using GhajariFinancialDepartmentProject.Domain.DTOs.OnlineSales;
using GhajariFinancialDepartmentProject.Domain.DTOs.Order;
using GhajariFinancialDepartmentProject.Domain.DTOs.PersonalityFactors;

namespace GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement
{
    public class ShowPeykSettlementForCreateDto
    {
        public string PeykSettlementId { get; set; }
        public string PeykId { get; set; }
        public string PeykName { get; set; }
        public long TotalSepidzFactor { get; set; }
        public long TotalPOSMachine { get; set; }
        public bool HaveALunch { get; set; }
        public long AmountFare { get; set; }
        public long AmountOfBuy { get; set; }
        public long PeykDebtRecive { get; set; }
        public long PeykDebtPayment { get; set; }
        public long PeykTip { get; set; }
        public long OverPay { get; set; }
        public long AmountCash { get; set; }
        public string POSName { get; set; }
        public bool IsFare { get; set; }

        public List<OrderDto> OrderDto{ get; set; }
        public List<CustomerDebtPaymentDto> CustomerDebtsPayment { get; set; }
        public List<CustomerDebtPaymentDto> CustomerDebtsRecive { get; set; }
        public List<DepositForPeykSettlementDto> VariziPeyments { get; set; }
        public List<OnlineOrderDto> OnlinePeyments { get; set; }
        public List<NotCountedForPeykSetllementDto> NotCounted { get; set; }
        public List<ImportantOrderDto> Importants { get; set; }
        public List<BuySomethingbByPeykDto> BuySomethingbByPeykViewModel { get; set; }
        public List<PersonalityFactorsDto> personalityFactorsViewModels { get; set; }
        public List<CustomerDebtPaymentDto> ReturnDeposits { get; set; }
    }
}
