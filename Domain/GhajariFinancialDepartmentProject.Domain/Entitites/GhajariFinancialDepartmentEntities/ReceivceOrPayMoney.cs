using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class ReceivceOrPayMoney : BaseEntity
    {
        #region Properties

        [Display(Name = "میزان دریافتی پول")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long AmountMoney { get; set; }


        [Display(Name = "توضیحات")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string Description { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }


        [Display(Name = "دریافتی است؟")]
        public bool IsRecive { get; set; }

        #endregion
    }
}
