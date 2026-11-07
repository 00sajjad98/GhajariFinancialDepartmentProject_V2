using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.TodayCashServices
{
    public interface ITodayCashServices
    {
        Task<long> GetTodayChashAsync(DateTime date);
    }
}
