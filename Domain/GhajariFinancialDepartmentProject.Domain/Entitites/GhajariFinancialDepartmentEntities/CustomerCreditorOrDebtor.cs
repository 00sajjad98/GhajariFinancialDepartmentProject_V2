
using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class CustomerCreditorOrDebtor : BaseEntity
    {
        #region Properties

        [Display(Name = "نام مشتری")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string CustomerId { get; set; }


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
    }
}
