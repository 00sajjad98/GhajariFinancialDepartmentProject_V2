using GhajariFinancialDepartmentProject.Domain.DTOs.AdminPanel;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PermissionConnectedTogetherService
{
    public interface IPermissionConnectedTogetherService
    {

        #region NormalMethods

        List<ShowPermissionConnectedTogetherDTO> GetAllShowPermissionConnectedTogetherDTOs();

        ShowPermissionConnectedTogetherDTO GetShowPermissionConnectedTogetherDTO(string id);

        List<PermissionConnectedTogether> GetAllPermissionDetailForThisPermission(string permissionId);

        void DeletePermissionConncetedTogetherWithPermissionIdAndPermissionDetailId(string permissionId, string permissionDetailId);

        #endregion

        #region AsyncMethods

        Task<List<ShowPermissionConnectedTogetherDTO>> GetAllShowPermissionConnectedTogetherDTOsAsync();

        Task<ShowPermissionConnectedTogetherDTO> GetShowPermissionConnectedTogetherDTOAsync(string id);

        Task<List<PermissionConnectedTogether>> GetAllPermissionDetailForThisPermissionAsync(string permissionId);

        Task DeletePermissionConncetedTogetherWithPermissionIdAndPermissionDetailIdAsync(string permissionId, string permissionDetailId);

        #endregion

    }
}
