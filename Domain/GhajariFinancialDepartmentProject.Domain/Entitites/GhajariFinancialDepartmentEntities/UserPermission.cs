using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class UserPermission : BaseEntity
    {
        #region Properties

        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string PermissionId { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string UserId { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PermissionId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Permission.UserPermissions))]
        public virtual Permission Permission { get; set; }


        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Users.UserPermissions))]
        public virtual Users User { get; set; }


        #endregion
    }
}
