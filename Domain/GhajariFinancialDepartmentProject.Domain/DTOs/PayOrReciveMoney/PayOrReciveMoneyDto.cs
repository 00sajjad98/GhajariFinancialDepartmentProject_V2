

namespace GhajariFinancialDepartmentProject.Domain.DTOs.PayOrReciveMoney
{
    public class PayOrReciveMoneyDto
    {
        public string PayId { get; set; }
        public string AmountMoney { get; set; }
        public string Description { get; set; }
        public string IsCashe { get; set; }
        public string ReturnDepositId { get; set; }
        public string PeykId { get; set; }
    }
}
