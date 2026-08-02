using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PersonalityFatctors : BaseEntity
    {
        #region Properties

        [Display(Name = "اشتراک مشتری")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string CustomerId { get; set; }


        [Display(Name = "نام مشتری")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string CustomerName { get; set; }


        [Display(Name = "مبلغ کل فاکتور")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public long Price { get; set; }


        [Display(Name = "نام پیک")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string PeykId { get; set; }


        [Display(Name = "نام صندوقدار")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string ReceptionId { get; set; }


        [Display(Name = "شماره فاکتور")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public int SepidzId { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.PersonalityFatctors))]
        public virtual Peyk Peyk { get; set; }

        [ForeignKey(nameof(ReceptionId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Users.PersonalityFatctors))]
        public virtual Users Reception { get; set; }

        #endregion
    }
}
