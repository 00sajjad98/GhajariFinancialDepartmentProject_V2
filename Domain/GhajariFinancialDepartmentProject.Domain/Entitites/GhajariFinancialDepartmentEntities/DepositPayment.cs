using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class DepositPayment : BaseEntity
    {
        #region Properties

        [Display(Name = "نام راننده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PekyId { get; set; }


        [Display(Name = "کد سپیدز")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int SepidzId { get; set; }


        [Display(Name = "کد اشتراک مشتری")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string CustomerId { get; set; }


        [Display(Name = "نام مشتری")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string CustomerName { get; set; }


        [Display(Name = "میزان پرداخت شده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AmountPayment { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }


        [Display(Name = "شیوه پرداخت")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PaymentMethod { get; set; }


        [Display(Name = "متعلق به تسویه پیک")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykSettlementId { get; set; }


        [Display(Name = "به حساب سامان واریز شده؟")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public bool IsDepositedToSamanBank { get; set; }
        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PekyId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.DepositPayments))]
        public virtual Peyk Peyk { get; set; }


        [ForeignKey(nameof(PeykSettlementId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.PeykSettlement.DepositPayments))]
        public virtual PeykSettlement PeykSettlement { get; set; }
        #endregion
    }
}
