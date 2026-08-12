using GhajariFinancialDepartmentProject.Domain.DTOs.Users;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.UserPermissionServices
{
    public interface IUserPermissionService
    {
        #region NormalMethods

        List<UserPermission> FindPermissionsByUserId(string storeProcedureName, string id);
        List<UserPermissionsFromViewSQL> findPermissionsByUserIdFromViewSQL(string storeProcedureName, string id);
        void DeleteUserPermission(string userId, string permissionId);

        #endregion

        #region AsyncMethods

        Task<List<UserPermission>> FindPermissionsByUserIdAsync(string storeProcedureName, string id);
        Task<List<UserPermissionsFromViewSQL>> findPermissionsByUserIdFromViewSQLAsync(string storeProcedureName, string id);
        Task DeleteUserPermissionAsync(string userId, string permissionId);

        #endregion
    }
}
