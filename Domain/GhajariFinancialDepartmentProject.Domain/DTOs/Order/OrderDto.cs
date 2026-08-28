namespace GhajariFinancialDepartmentProject.Domain.DTOs.Order
{
public class OrderDto
    {
        public string Num { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public long Price { get; set; }
        public string Address { get; set; }
        public bool IsDebt { get; set; }
        public bool IsPersonality { get; set; }
        public string Toz { get; set; }
    }
}
