using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using System.Globalization;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.DateTimeConverterServices
{
    public class DateTimeConverterService : IDateTimeConverterService
    {
        public DateTime ConvertPersianDateToEnglishDate(string datetime)
        {
            List<int> dateSplited = new List<int>();
            foreach (var date in datetime.Split("/"))
            {
                dateSplited.Add(Convert.ToInt32(date));
            }
            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(dateSplited[0], dateSplited[1], dateSplited[2], pc).Date;
            return dt;
        }

        public string ConvertEnglishDateToPersianDate(DateTime datetime)
        {
            PersianCalendar persianCalendar = new PersianCalendar();
            return persianCalendar.GetYear(datetime) + " / " + persianCalendar.GetMonth(datetime) + " / " +
                   persianCalendar.GetDayOfMonth(datetime);
        }
    }
}
