using System.ComponentModel.DataAnnotations;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariSite
{
    public class DelivererInDates
    {
        #region Porperties
        [Key]
        public int DelivererID { get; set; }
        public long Cost { get; set; }
        public int CountOfDeliver { get; set; }
        public long OwnCost { get; set; }
        public DateTime DateTime { get; set; }
        public long SnappFoodCost { get; set; }
        public int Shift { get; set; }
        #endregion
    }
}
