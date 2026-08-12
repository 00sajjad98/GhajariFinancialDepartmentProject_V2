namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CashDeskService
{
    public interface IChashDeskService
    {
        long GetYeasterDayChash_BeforeTodayDataSaved();
        long GetYeasterDayChash_AfterTodayDataSaved();
    }
}
