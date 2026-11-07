using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Domain.DTOs.CashDesk
{
    public class ShowCashDeskDTO
    {
        public List<DescriptionOfCashDesk> DescriptionOfCashDesks { get; set; }
        public List<PiazShops> PiazShopsList { get; set; }
        public long SnappFoodCash { get; set; }
        public long SnappFoodCashFare { get; set; }
        public long TodayCash { get; set; }
        public long YesterdayCash { get; set; }
        public List<Entitites.GhajariFinancialDepartmentEntities.Kadri> Kadris{ get; set; }
        public long ReceptionPos { get; set; }
        public long NewSaman { get; set; }
        public long OldSaman { get; set; }
        public List<DepositPayment> AllDeposit { get; set; }
        public List<ReceivceOrPayMoney> AllRecives { get; set; }
        public List<ReceivceOrPayMoney> AllPayment { get; set; }
        public byte Day{ get; set; }
        public string MonthName { get; set; }
        public int Year { get; set; }
        public long Malyat{ get; set; }
        public long TotalSales{ get; set; }
        public long AdadAvalResult{ get; set; }
        public long SiteSales{ get; set; }
        public long SnappFoodSales{ get; set; }
        public List<Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment> CustomerDebtPayment{ get; set; }
        public List<Entitites.GhajariFinancialDepartmentEntities.CustomerDebtRecive> CustomerDebtRecive{ get; set; }
        public List<CustomerCreditorOrDebtor> CustomerDebtorOrCreditor { get; set; }
        public List<CustomerCreditorOrDebtor> CustomerDebtor { get; set; }
        public List<CustomerCreditorOrDebtor> CustomerCreditor { get; set; }
        public long SnappFoodCost { get; set; }
        public List<CompeniesSalesViewModel> CompanySales { get; set; }
        public List<Entitites.GhajariFinancialDepartmentEntities.PeykSettlement> PeykFare { get; set; }
        public List<Entitites.GhajariFinancialDepartmentEntities.PeykSettlement> PeykSettlements { get; set; }
        public long Result { get; set; }

    }
}
