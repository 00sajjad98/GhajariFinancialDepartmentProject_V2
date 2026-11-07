using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DescriptionOfCashDeskServices
{
    public interface IDescriptionOfCashDeskServices
    {
        Task<List<DescriptionOfCashDesk>> GetAllDecriptionsForThisTime(DateTime date);
    }
}
