namespace GhajariFinancialDepartmentProject.Domain.DTOs.AdminPanel
{
    public class ShowPermissionConnectedTogetherDTO
    {
        #region Properties

        public string Id { get; set; }
        public string PermissionId { get; set; }
        public string PermissionDetailId { get; set; }
        public string EnglishName { get; set; }
        public string PersianName { get; set; }
        public string EnglishName_PermissionDetails { get; set; }
        public string PersianName_PermissionDetails { get; set; }

        #endregion
    }
}
