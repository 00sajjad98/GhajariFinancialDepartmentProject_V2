using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class CashDeskClose : BaseEntity
    {
        #region Properties

        [Display(Name = "عدد اول")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AdadAval { get; set; }


        [Display(Name = "جمع کل دریافتی ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalReciveMoney { get; set; }


        [Display(Name = "جمع کل پرداختی ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalPayMoney { get; set; }


        [Display(Name = "عدد اول مهنای دریافتی ها و پرداختی ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Difference { get; set; }


        [Display(Name = "میزان پول نقد")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AmountCashMoney { get; set; }


        [Display(Name = "نتیجه")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Result { get; set; }


        [Display(Name = "نهایی شده؟")]
        public bool IsFinal { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }
        #endregion
    }
}
