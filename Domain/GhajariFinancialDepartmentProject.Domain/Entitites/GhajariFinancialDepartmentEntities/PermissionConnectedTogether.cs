using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PermissionConnectedTogether : BaseEntity
    {
        #region Properties

        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string PermissionId { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string PermissionDetailId { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PermissionId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Permission.PermissionConnectedTogethers))]
        public virtual Permission Permission { get; set; }


        [ForeignKey(nameof(PermissionDetailId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.PermissionDetail.PermissionConnectedTogethers))]
        public virtual PermissionDetail PermissionDetail { get; set; }

        #endregion
    }
}
