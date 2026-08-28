namespace GhajariFinancialDepartmentProject.Domain.DTOs.OnlineSales
{
    public class OnlineOrderDto
    {
        public string SepidzId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public long AmountPayment { get; set; }
        public long AmountPaymentByCustomer { get; set; }
    }
}
