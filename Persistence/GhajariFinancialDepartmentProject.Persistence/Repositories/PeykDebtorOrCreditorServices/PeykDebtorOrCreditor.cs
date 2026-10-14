using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtorOrCreditorServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykCreditorOrDebtor;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtorOrCreditorServices
{
    public class PeykDebtorOrCreditor : IPeykDebtorOrCreditor
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly IDapperGenericRepository<PeykCreditorOrDebtor> _repository;

        public PeykDebtorOrCreditor(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<PeykCreditorOrDebtor> repository)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _repository = repository;
        }

        public async Task InsertEntity(string storeProcedureName, object parameter)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    await DbConnection.ExecuteAsync(storeProcedureName, param: parameter, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task InsertEntity(PeykCreditorOrDebtorDTO dto)
        {
            DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
            dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 3);
            dynamicParametersForOnlinePayment.Add("@Id", Guid.NewGuid().ToString());
            dynamicParametersForOnlinePayment.Add("@DateCreated", DateTime.Now);
            dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForOnlinePayment.Add("@IsHide", "false");
            dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
            dynamicParametersForOnlinePayment.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment.Add("@PeykId", dto.PeykId);
            dynamicParametersForOnlinePayment.Add("@Amount", Convert.ToInt64(dto.Amount.Replace(",", "")));
            dynamicParametersForOnlinePayment.Add("@Description", (dto.IsDebtor) ? "ثبت بدهی " : "طلب کار شد ");
            dynamicParametersForOnlinePayment.Add("@IsDebtor", dto.IsDebtor);
            dynamicParametersForOnlinePayment.Add("@IsCheckout", false);
            dynamicParametersForOnlinePayment.Add("@UserId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
            await _repository.InsertEntityAsync("PeykCreditorOrDebtorStoreProcedure",
                dynamicParametersForOnlinePayment);
        }
    }
}
