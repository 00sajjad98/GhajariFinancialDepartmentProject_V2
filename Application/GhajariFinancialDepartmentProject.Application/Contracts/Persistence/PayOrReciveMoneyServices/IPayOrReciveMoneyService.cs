using GhajariFinancialDepartmentProject.Domain.DTOs.PayOrReciveMoney;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices
{
    public interface IPayOrReciveMoneyService
    {
        Task<List<ReceivceOrPayMoney>> GetAllPaysForToday();
        Task<PayOrReciveMoneyDto> CreatePayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> EditPayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> EditPayMoneyWithPeykId(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> DeletePayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);

        Task<List<ReceivceOrPayMoney>> GetAllRecivesForToday();
        Task<PayOrReciveMoneyDto> CreateReciveMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> EditReciveMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> EditReciveMoneyWithPeykId(PayOrReciveMoneyDto payOrReciveMoneyDto);
        Task<PayOrReciveMoneyDto> DeleteReciveMoney(PayOrReciveMoneyDto payOrReciveMoneyDto);
    }
}
