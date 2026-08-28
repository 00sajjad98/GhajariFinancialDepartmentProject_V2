namespace GhajariFinancialDepartmentProject.Domain.DTOs.NotCounted
{
    public class NotCountedForPeykSetllementDto
    {
        public string SepidzId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public long AmountPayment { get; set; }
        public string Toz { get; set; }
    }
}
