namespace GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank
{
    public class DepositToSamanBankDto
    {
        public int Counter { get; set; }
        public string CustomerName { get; set; }
        public long Amount { get; set; }
        public string PeykName { get; set; }
        public bool IsSamanBank { get; set; }
    }
}
