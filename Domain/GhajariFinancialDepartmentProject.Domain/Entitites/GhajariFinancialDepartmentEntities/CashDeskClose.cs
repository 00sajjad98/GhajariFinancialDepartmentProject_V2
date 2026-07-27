using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class CashDeskClose : BaseEntity
    {
        #region Properties

        [Display(Name = "عدد اول")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int AdadAval { get; set; }


        [Display(Name = "جمع کل دریافتی ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int TotalReciveMoney { get; set; }


        [Display(Name = "جمع کل پرداختی ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int TotalPayMoney { get; set; }


        [Display(Name = "عدد اول مهنای دریافتی ها و پرداختی ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int Difference { get; set; }


        [Display(Name = "میزان پول نقد")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int AmountCashMoney { get; set; }


        [Display(Name = "نتیجه")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int Result { get; set; }


        [Display(Name = "نهایی شده؟")]
        public bool IsFinal { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }
        #endregion
    }
}
