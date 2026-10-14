using GhajariFinancialDepartmentProject.Domain.DTOs.Zoopaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ZoodPazServices
{
    public interface IZoodPazService
    {
        Task CreateZoodPazSales(ZoodPazDto zoodPazDto);
        Task UpdateZoodPazSales(ZoodPazDto zoodPazDto);
    }
}
