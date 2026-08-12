using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices
{
    public interface IPayOrReciveMoneyService
    {
        Task<List<ReceivceOrPayMoney>> GetAllPaysForToday();
        Task<List<ReceivceOrPayMoney>> GetAllRecivesForToday();
    }
}
