using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.BuySomethingServices
{
    public interface IBuySomethingServices
    {
        Task CreatePeykBuySomething(BuySomethingbByPeykInternal dto,string peykId,string peykSettlementId);
        Task UpdatePeykBuySomething(BuySomethingbByPeykInternal dto,string peykId,string peykSettlementId);
    }
}
