using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariSite;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices
{
    public interface IDeliverersService
    {
        #region Methods
        Task<List<PiazDelivers>> GetAllDeliverersAsync();
        Task<DelivererInDates> AmountFarePeyk(int piazDelivererId,DateTime date);

        #endregion
    }
}
