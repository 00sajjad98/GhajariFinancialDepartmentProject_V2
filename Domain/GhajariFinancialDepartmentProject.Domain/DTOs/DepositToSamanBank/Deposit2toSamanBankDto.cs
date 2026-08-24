namespace GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank
{
    public class Deposit2toSamanBankDto
    {
        public string DepoId { get; set; }
        public string Description { get; set; }
        public string Amount { get; set; }
        public int CustomerId { get; set; }
        public bool IsDepositToSamanBank { get; set; }
        public string? PersianDate { get; set; }
        public bool HasDebtRecive { get; set; }
    }
}
