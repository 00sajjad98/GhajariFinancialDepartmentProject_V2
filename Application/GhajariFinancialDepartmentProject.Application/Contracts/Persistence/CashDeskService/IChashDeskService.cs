using GhajariFinancialDepartmentProject.Domain.DTOs.CashDesk;
using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CashDeskService
{
    public interface IChashDeskService
    {
        long GetYeasterDayChash_BeforeTodayDataSaved();
        long GetYeasterDayChash_AfterTodayDataSaved();
        Task<ShowCashDeskDTO> CalculateTodayCashDesk(DateTime date);
        Task<long> SnappFoodFare();
        List<CompeniesSalesViewModel> CreateCompeniesSalesDto(List<PiazShops> orders);
    }
}
