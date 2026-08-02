using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PeykCreditorOrDebtor : BaseEntity
    {
        #region Properties

        [Display(Name = "نام راننده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykId { get; set; }


        [Display(Name = "مقدار")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Amount { get; set; }


        [Display(Name = "توضیحات")]
        public string Description { get; set; }


        [Display(Name = "بدهکار شد؟")]
        public bool IsDebtor { get; set; }


        [Display(Name = "تسویه شده")]
        public bool IsCheckout { get; set; }


        [Display(Name = "نام صندوقدار")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string UserId { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.PeykCreditorOrDebtors))]
        public virtual Peyk Peyk { get; set; }


        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Users.PeykCreditorOrDebtors))]
        public virtual Users User { get; set; }

        #endregion
    }
}
