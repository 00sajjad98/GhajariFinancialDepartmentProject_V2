using GhajariFinancialDepartmentProject.Domain.Entitites.Piaz;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PiazServices
{
    public interface ICustomerFromPiazService
    {
        Task<List<PiazUsers>> GetAllNewCustomerForToday(string datetime);
    }
}
