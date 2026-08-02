using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class DepositPayment2 : BaseEntity
    {
        #region Properties

        [Display(Name = "میزان پول واریز شده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Amount { get; set; }


        [Display(Name = "اشتراک مشتری")]
        public int CustomerId { get; set; }


        [Display(Name = "نام صندوق دار")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string ReceptionId { get; set; }


        [Display(Name = "توضیحات")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string Description { get; set; }


        [Display(Name = "به سامان واریز شد")]
        public bool IsDepositToSamanBank { get; set; }
        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(ReceptionId))]
        [InverseProperty(nameof(Users.DepositPayment2))]
        public virtual Users User { get; set; }

        #endregion
    }
}
