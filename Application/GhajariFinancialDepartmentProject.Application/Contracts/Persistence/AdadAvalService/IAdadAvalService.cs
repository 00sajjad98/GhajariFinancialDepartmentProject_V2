using GhajariFinancialDepartmentProject.Domain.DTOs.AdadAval;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService
{
    public interface IAdadAvalService
    {
        Task<AdadAval> GetAdadAvalForToday();
        Task<AdadAvalDto> InsertAdadAval(AdadAvalDto adadAvalDto);
        Task<AdadAvalDto> UpdateAdadAval(AdadAvalDto adadAvalDto);
    }
}
