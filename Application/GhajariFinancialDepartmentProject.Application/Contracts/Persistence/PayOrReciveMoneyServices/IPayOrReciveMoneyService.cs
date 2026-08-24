using GhajariFinancialDepartmentProject.Domain.DTOs.PayOrReciveMoney;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices
{
    public interface IPayOrReciveMoneyService
    {
        Task<List<ReceivceOrPayMoney>> GetAllPaysForToday();
        Task<List<ReceivceOrPayMoney>> GetAllRecivesForToday();
        Task<PayOrReciveMoneyDto> CreatePayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> EditPayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> DeletePayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);

    }
}
