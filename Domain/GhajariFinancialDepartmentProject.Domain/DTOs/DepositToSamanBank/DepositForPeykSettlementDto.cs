namespace GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank
{
    public class DepositForPeykSettlementDto
    {
        public string SepidzId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public long AmountPayment { get; set; }
        public bool SamanBank { get; set; }
        public string FirstExtraProperty { get; set; }
        public string SecondExtraProperty { get; set; }
        public long ChangeAmountPayment { get; set; }
    }
}
