namespace GhajariFinancialDepartmentProject.Domain.DTOs.CustomerDebtPayment
{
    public class CustomerDebtPaymentDto
    {
        public string SepidzId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string AmountPayment { get; set; }
        public string Date { get; set; }
    }
}
