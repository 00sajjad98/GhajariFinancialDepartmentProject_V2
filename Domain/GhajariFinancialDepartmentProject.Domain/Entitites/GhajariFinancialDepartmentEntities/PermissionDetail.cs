using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PermissionDetail : BaseEntity
    {
        #region Ctor

        public PermissionDetail()
        {
            ParentIdForeignKeyCollection = new HashSet<PermissionDetail>();
            PermissionConnectedTogethers = new HashSet<PermissionConnectedTogether>();
        }

        #endregion

        #region Properties

        [Display(Name = "نام انگلیسی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string EnglishName { get; set; }


        [Display(Name = "نام فارسی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string PersianName { get; set; }


        [Display(Name = "فعال است؟")]
        public bool IsActive { get; set; }


        [Display(Name = "بی پدر است؟")]
        [AllowNull]
        public string ParentId { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(ParentId))]
        [InverseProperty(nameof(PermissionDetail.ParentIdForeignKeyCollection))]
        public virtual PermissionDetail ParentIDForeignKey { get; set; }


        [InverseProperty(nameof(PermissionDetail.ParentIDForeignKey))]
        public virtual ICollection<PermissionDetail> ParentIdForeignKeyCollection { get; set; }


        [InverseProperty(nameof(PermissionConnectedTogether.PermissionDetail))]
        public virtual ICollection<PermissionConnectedTogether> PermissionConnectedTogethers { get; set; }

        #endregion
    }
}