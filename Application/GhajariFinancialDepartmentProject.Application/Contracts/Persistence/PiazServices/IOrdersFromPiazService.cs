using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices
{
    public interface IOrdersFromPiazService
    {
        Task<List<PiazShops>> GetAllOrdersForThisDateFromPiazShops(string date);
        Task<List<PiazShops>> GetAllOrdersForThisDateFromPiazShopsWithPeykId(string peykId,string? date);
        Task<long> GetAllOrdersWithoutTaxForThisDateFromPiazShops(string date);
    }
}
