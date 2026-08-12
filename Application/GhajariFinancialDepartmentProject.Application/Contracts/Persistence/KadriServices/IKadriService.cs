using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.KadriServices
{
    public interface IKadriService
    {
        Task<List<Kadri>> GetAllKadrisForThisCashDesk();
    }
}
