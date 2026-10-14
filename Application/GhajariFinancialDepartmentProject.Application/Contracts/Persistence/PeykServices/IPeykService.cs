using GhajariFinancialDepartmentProject.Domain.DTOs.PeykCreditorOrDebtor;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykServices
{
    public interface IPeykService
    {
        Task<List<Peyk>> ShowTodayPeyks();
        Task InsertPeykFromPiaz();
        Task<PeykCreditorOrDebtorDTO> CreatePeykCreditorOrDebtor(PeykCreditorOrDebtorDTO dto);
    }
}
