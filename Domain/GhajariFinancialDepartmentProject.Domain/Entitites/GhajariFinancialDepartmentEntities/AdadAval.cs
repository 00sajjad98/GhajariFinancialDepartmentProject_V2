using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class AdadAval : BaseEntity
    {
        #region Properties

        [Display(Name = "فروش کل سپیدز")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalSalesFromSepidz { get; set; }


        [Display(Name = "فروش کل اسنپ فود")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalSalesFromSnappFood { get; set; }


        [Display(Name = "فروش کل سایت")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalSalesFromGhajariWebSite { get; set; }


        [Display(Name = "جمع کل کرایه ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalPeykFare { get; set; }


        [Display(Name = "جمع کل واریزی های سامان")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalSamanBankRecived { get; set; }


        [Display(Name = "دستگاه پز رسپیشن")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long ReceptionPOS { get; set; }


        [Display(Name = "دستگاه پز حضوری")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long HozoriPOS { get; set; }


        [Display(Name = "جمع کل دستگاه پز پیک ها")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalPeykPOS { get; set; }


        [Display(Name = "جمع کل فاکتور های تسویه نشده")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long TotalNotCouned { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long FirstPersonalityFactor { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long SecondPersonalityFactor { get; set; }


        [Display(Name = "تاریخ شمسی")]
        public DateTime PersianDate { get; set; }


        [Display(Name = "عدد اول")]
        public long Result { get; set; }

        #endregion
    }
}
