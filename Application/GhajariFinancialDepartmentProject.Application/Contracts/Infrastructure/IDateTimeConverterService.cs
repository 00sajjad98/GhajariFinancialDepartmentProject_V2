namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IDateTimeConverterService
    {
        DateTime ConvertPersianDateToEnglishDate(string datetime);
        string ConvertEnglishDateToPersianDate(DateTime datetime);
    
    }
}
