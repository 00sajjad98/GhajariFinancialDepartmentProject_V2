using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PermissionDetailServices
{
    public interface IPermissionDetailService
    {
        #region NormalMethods

        List<PermissionDetail> GetAllPermissionWhereParentIdIsNull();

        #endregion

        #region AsyncMethods

        Task<List<PermissionDetail>> GetAllPermissionWhereParentIdIsNullAsync();

        #endregion
    }
}
