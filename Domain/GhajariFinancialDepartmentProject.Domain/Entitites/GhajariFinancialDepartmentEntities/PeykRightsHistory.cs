using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class PeykRightsHistory : BaseEntity
    {
        #region properties

        public string PeykId { get; set; }
        public DateTime StartedDate { get; set; }
        public DateTime EndedDate { get; set; }
        public int AmountPayment { get; set; }
        public int Diffrence { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.PeykRightsHistories))]
        public virtual Peyk Peyk { get; set; }

        #endregion
    }
}
