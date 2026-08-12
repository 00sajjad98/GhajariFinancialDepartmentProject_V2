using GhajariFinancialDepartmentProject.Domain.Enums;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure
{
    public interface IAlertService
    {
        object ShowAlert(SweetAlertIcon sweetAlertIcon, string title, string text);
    }
}
