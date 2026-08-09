using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class TodayChash
    {
        #region Properties

        [Key]
        public string Id { get; set; }
        public long TodayChashMoney { get; set; }
        public DateTime CreatedDate { get; set; }

        #endregion
    }
}
