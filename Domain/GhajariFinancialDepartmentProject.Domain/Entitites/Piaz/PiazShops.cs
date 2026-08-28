namespace GhajariFinancialDepartmentProject.Domain.Entitites.Piaz
{
    public class PiazShops
    {
        #region Properties
        public string ShopCode { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime OrderedDateTime { get; set; }
        public long TotalDiscount { get; set; }
        public long RoundedWithDeliveryPrice { get; set; }
        public int DelivererID { get; set; }
        public string DelivererName { get; set; }
        public long DeliveryPrice { get; set; }
        public string FullAddress { get; set; }
        public string ClientName { get; set; }
        public long VAT { get; set; }
        //public string Bes { get; set; }
        //public string Bed { get; set; }
        public string Description { get; set; }
        public int ShopSts { get; set; }
        public int ShopType { get; set; }
        public bool OnlinePay { get; set; }
        public bool Debtor { get; set; }

        #endregion
    }
}
