using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PeykBuySomething : BaseEntity
    {
        #region Properties

        [Display(Name = "نام راننده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykId { get; set; }


        [Display(Name = "متعلق به تسویه پیک")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykSettlementId { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }


        [Display(Name = "میزان پرداخت شده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Amount { get; set; }


        [Display(Name = "بابت")]
        [MaxLength(250, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string Description { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.PeykBuySomethings))]
        public virtual Peyk Peyk { get; set; }


        [ForeignKey(nameof(PeykSettlementId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.PeykSettlement.PeykBuySomethings))]
        public virtual PeykSettlement PeykSettlement { get; set; }

        #endregion
    }
}
