using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Domain.Enums;
using Newtonsoft.Json;

namespace GhajariFinancialDepartmentProject.Infrastructure.Services.AlertServices
{
    public class AlertService : IAlertService
    {
        public object ShowAlert(SweetAlertIcon sweetAlertIcon, string title, string text)
        {
            object alertContent = new
            {
                text = text,
                title = title,
                sweetAlertIcon = sweetAlertIcon.ToString()
            };
            return JsonConvert.SerializeObject(alertContent);
        }
    }
}
