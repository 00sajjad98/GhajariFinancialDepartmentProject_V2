namespace GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtorOrCreditorServices
{
    public interface IPeykDebtorOrCreditor
    {
        Task InsertEntity(string storeProcedureName, object parameter);
    }
}
