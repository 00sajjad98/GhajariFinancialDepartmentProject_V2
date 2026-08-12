using GhajariFinancialDepartmentProject.Domain.Entitites.Common;

namespace GhajariFinancialDepartmentProject.Domain.DTOs.Users
{
    public class UserPermissionsFromViewSQL : BaseEntity
    {
        public string UserId { get; set; }
        public string PermissionId { get; set; }
        public string FirstName { get; set; }
        public string lastName { get; set; }
        public string EnglishName { get; set; }
        public string PersianName { get; set; }
    }
}
