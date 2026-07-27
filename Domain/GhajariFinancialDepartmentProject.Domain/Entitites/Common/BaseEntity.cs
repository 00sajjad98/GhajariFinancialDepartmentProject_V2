
using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.Common
{
    public class BaseEntity
    {
        #region Properties

        [Key]
        public string Id { get; set; }


        [Display(Name = "تاریخ ایجاد")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public DateTime DateCreated { get; set; }


        [Display(Name = "تاریخ آخرین تغییر")]
        public DateTime DateModified { get; set; }


        [Display(Name = "حذف شده؟")]
        public bool IsHide { get; set; }


        [Display(Name = "تاریخ حذف")]
        public DateTime DateOfHiding { get; set; }


        [Display(Name = "ایجاد شد توسط")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string CreatedDataBy { get; set; }


        [Display(Name = "تغییر یافت توسط")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ModifiedDataBy { get; set; }

        #region Unnecessary Properties

        public virtual string? FirstExtraProperty { get; set; }

        public virtual string? SecondExtraProperty { get; set; }

        public virtual string? ThirdExtraProperty { get; set; }

        public virtual string? FourthExtraProperty { get; set; }

        public virtual string? FifthExtraProperty { get; set; }

        #endregion

        #endregion

    }
}
