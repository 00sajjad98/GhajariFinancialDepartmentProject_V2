using GhajariFinancialDepartmentProject.Domain.Entitites.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities
{
    public class ZoodpazSales : BaseEntity
    {
        #region Properties

        public string PeykId { get; set; }
        public string PeykSettlementId { get; set; }
        public int Amount { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(PeykId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.Peyk.ZoodpazSalesCollection))]
        public virtual Peyk Peyk { get; set; }


        [ForeignKey(nameof(PeykSettlementId))]
        [InverseProperty(nameof(Entitites.GhajariFinancialDepartmentEntities.PeykSettlement.ZoodpazSalesCollection))]
        public virtual PeykSettlement PeykSettlement { get; set; }

        #endregion
    }
}
