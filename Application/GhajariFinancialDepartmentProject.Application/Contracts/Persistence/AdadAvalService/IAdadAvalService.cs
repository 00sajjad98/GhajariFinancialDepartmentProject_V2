using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService
{
    public interface IAdadAvalService
    {
        Task<AdadAval> GetAdadAvalForToday();
    }
}
