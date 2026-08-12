using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices
{
    public interface IDeliverersService
    {
        #region Methods
        Task<List<PiazDelivers>> GetAllDeliverersAsync();
        #endregion
    }
}
