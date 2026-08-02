using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PeykSettlement : BaseEntity
    {
        #region Ctor

        public PeykSettlement()
        {
            OnlinePayments = new HashSet<OnlinePayment>();
            DepositPayments = new HashSet<DepositPayment>();
            CustomerDebtPayments = new HashSet<CustomerDebtPayment>();
            CustomerDebtRecives = new HashSet<CustomerDebtRecive>();
            PeykBuySomethings = new HashSet<PeykBuySomething>();
            ZoodpazSalesCollection = new HashSet<ZoodpazSales>();
            ReturnDeposits = new HashSet<ReturnDeposit>();
        }

        #endregion

        #region Properties

        [Display(Name = "نام راننده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykId { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }


        [Display(Name = "جمع کل فاکتور های سپیدز")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalSepidzFactor { get; set; }


        [Display(Name = "جمع کل دستگاه پز")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalPOSMachine { get; set; }


        [Display(Name = "جمع کل آنلاین")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalOnlinePayment { get; set; }


        [Display(Name = "جمع کل واریزی ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalVariziPayment { get; set; }


        [Display(Name = "جمع کل تسویه برای فردا")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalNextDayPayment { get; set; }


        [Display(Name = "جمع کل دریافت بدهی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalReviceMoney { get; set; }


        [Display(Name = "جمع کل پرداخت بدهی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalPayMoney { get; set; }


        [Display(Name = "نام تسویه کننده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string UserId { get; set; }


        [Display(Name = "مبلغ ناهار")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long HaveALunch { get; set; }


        [Display(Name = "مبلغ کرایه")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AmountFare { get; set; }


        [Display(Name = "مبلغ خرید برای رستوران")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AmountOfBuy { get; set; }


        [Display(Name = "فاکتور هایی که پرسنلی هستند")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AmountOfPersonalityFish { get; set; }


        [Display(Name = "دریافت بدهی از پیک")]
        public long PeykDebtRecive { get; set; }


        [Display(Name = "پرداخت بدهی به پیک")]
        public long PeykDebtPayment { get; set; }


        [Display(Name = "انعام پیک")]
        public long PeykTip { get; set; }


        [Display(Name = "اضافه داد")]
        public long OverPay { get; set; }


        [Display(Name = "میزان پول نقد")]
        public long AmountCash { get; set; }


        [Display(Name = "جمع بدهکاری مشتری")]
        public long TotalCustomerDebt { get; set; }


        [Display(Name = "جمع طلبکار شدن مشتری")]
        public long TotalCustomerCreditor { get; set; }


        [Display(Name = "نتیجه")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Result { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.PeykSettlements))]
        public virtual Peyk Peyk { get; set; }


        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Users.PeykSettlements))]
        public virtual Users User { get; set; }


        [InverseProperty(nameof(OnlinePayment.PeykSettlement))]
        public virtual ICollection<OnlinePayment> OnlinePayments { get; set; }


        [InverseProperty(nameof(DepositPayment.PeykSettlement))]
        public virtual ICollection<DepositPayment> DepositPayments { get; set; }


        [InverseProperty(nameof(CustomerDebtPayment.PeykSettlement))]
        public virtual ICollection<CustomerDebtPayment> CustomerDebtPayments { get; set; }


        [InverseProperty(nameof(CustomerDebtRecive.PeykSettlement))]
        public virtual ICollection<CustomerDebtRecive> CustomerDebtRecives { get; set; }


        [InverseProperty(nameof(PeykBuySomething.PeykSettlement))]
        public virtual ICollection<PeykBuySomething> PeykBuySomethings { get; set; }

        [InverseProperty(nameof(ZoodpazSales.PeykSettlement))]
        public virtual ICollection<ZoodpazSales> ZoodpazSalesCollection { get; set; }

        [InverseProperty(nameof(ReturnDeposit.PeykSettlement))]
        public virtual ICollection<ReturnDeposit> ReturnDeposits { get; set; }
        #endregion
    }
}
