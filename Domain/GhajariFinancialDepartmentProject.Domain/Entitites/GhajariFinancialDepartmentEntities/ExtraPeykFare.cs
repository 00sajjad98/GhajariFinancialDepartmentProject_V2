using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class ExtraPeykFare : BaseEntity
    {
        #region Properties

        public string PeykId { get; set; }
        public string PeykName { get; set; }
        public long Amount { get; set; }
        public bool GetIt { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.ExtraPeykFares))]
        public virtual Peyk Peyk { get; set; }

        #endregion
    }
}
