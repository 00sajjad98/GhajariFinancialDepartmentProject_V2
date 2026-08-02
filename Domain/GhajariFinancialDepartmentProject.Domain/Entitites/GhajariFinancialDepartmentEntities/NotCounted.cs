using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class NotCounted : BaseEntity
    {
        // فاکتور هایی که تسویه روز بعد هستند
        #region Properties

        [Display(Name = "نام رسپشن")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string UserId { get; set; }


        [Display(Name = "شماره فاکتور")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int SepidzId { get; set; }


        [Display(Name = "نام پیک")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykId { get; set; }


        [Display(Name = "تاریخ شمسی")]
        [DataType(DataType.Date)]
        public DateTime PersianDate { get; set; }


        [Display(Name = "کد اشتراک مشتری")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string CustomerId { get; set; }


        [Display(Name = "نام مشتری")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string CustomerName { get; set; }


        [Display(Name = "مبلغ بدهکار شده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Amount { get; set; }


        [Display(Name = "توضیحات")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string Description { get; set; }
        #endregion

        #region Navigation Properties

        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Users.NotCounteds))]
        public virtual Users Users { get; set; }


        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.NotCounteds))]
        public virtual Peyk Peyk { get; set; }

        #endregion
    }
}
