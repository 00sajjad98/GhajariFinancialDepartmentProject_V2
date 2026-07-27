using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class Permission : BaseEntity
    {
        #region Ctor

        public Permission()
        {
            PermissionConnectedTogethers = new HashSet<PermissionConnectedTogether>();
            UserPermissions = new HashSet<UserPermission>();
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

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(PermissionConnectedTogether.Permission))]
        public virtual ICollection<PermissionConnectedTogether> PermissionConnectedTogethers { get; set; }


        [InverseProperty(nameof(UserPermission.Permission))]
        public virtual ICollection<UserPermission> UserPermissions { get; set; }

        #endregion
    }
}
