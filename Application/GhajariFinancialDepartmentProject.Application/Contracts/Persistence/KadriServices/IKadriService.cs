using GhajariFinancialDepartmentProject.Domain.DTOs.Kadri;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.KadriServices
{
    public interface IKadriService
    {
        Task<List<Kadri>> GetAllKadrisForThisDate(DateTime date);
        Task<KadriDTO> CreateKadri(KadriDTO  kadriDTO);
        Task<KadriDTO> GetKadriById(string id);
        Task<KadriDTO> UpdateKadri(KadriDTO kadriDto);
        Task<KadriDTO> DeleteKadriById(KadriDTO kadriDto);
    }
}
