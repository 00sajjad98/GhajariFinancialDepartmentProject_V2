using GhajariFinancialDepartmentProject.Domain.DTOs.PeykCreditorOrDebtor;

namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtorOrCreditorServices
{
    public interface IPeykDebtorOrCreditor
    {
        Task InsertEntity(string storeProcedureName, object parameter);
        Task InsertEntity(PeykCreditorOrDebtorDTO dto);
    }
}
