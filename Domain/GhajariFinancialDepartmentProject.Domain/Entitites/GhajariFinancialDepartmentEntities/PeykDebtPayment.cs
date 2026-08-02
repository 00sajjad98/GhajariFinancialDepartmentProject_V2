using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PeykDebtPayment : BaseEntity
    {
        #region Properties

        [Display(Name = "شناسه پیک")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykId { get; set; }


        [Display(Name = "میزان پرداخت شده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AmountPayment { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }


        [Display(Name = "توضیحات")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]

        public string Description { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.PeykDebtPayments))]
        public virtual Peyk Peyk { get; set; }

        #endregion
    }
}
