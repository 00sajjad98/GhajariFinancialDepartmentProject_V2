using System.Security.Claims;
using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerCreditorOrDebtorServices
{
    public class CustomerCreditorOrDebtorService : ICustomerCreditorOrDebtorService
    {
        private readonly IDapperGenericRepository<CustomerCreditorOrDebtor> _repository;

        public CustomerCreditorOrDebtorService(IDapperGenericRepository<CustomerCreditorOrDebtor> repository)
        {
            _repository = repository;
        }
        public async Task<PersonalityFactorInternal> CreateCustomerCreditorOrDebtor(PersonalityFactorInternal personalityFactorInternal, string peykId, string peykSettlementId, string personalId)
        {
            DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
            dynamicParametersForBuySomething.Add("@Number_Of_Query", 3);
            dynamicParametersForBuySomething.Add("@Id", Guid.NewGuid().ToString());
            dynamicParametersForBuySomething.Add("@DateCreated", DateTime.Now);
            dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
            dynamicParametersForBuySomething.Add("@IsHide", "false");
            dynamicParametersForBuySomething.Add("@DateOfHiding", "");
            dynamicParametersForBuySomething.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForBuySomething.Add("@CustomerId", personalityFactorInternal.CustomerId);
            dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(personalityFactorInternal.Price.Replace(",", "")));
            dynamicParametersForBuySomething.Add("@Description", "ثبت بدهی");
            dynamicParametersForBuySomething.Add("@IsDebtor", true);
            dynamicParametersForBuySomething.Add("@IsCheckout", false);
            dynamicParametersForBuySomething.Add("@UserId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
            dynamicParametersForBuySomething.Add("@FirstExtraProperty", peykId);
            dynamicParametersForBuySomething.Add("@SecondExtraProperty", peykSettlementId);
            dynamicParametersForBuySomething.Add("@ThirdExtraProperty", personalId);
            await _repository.InsertEntityAsync("CustomerDebtorORCreditorStoreProcedure", dynamicParametersForBuySomething);
            return personalityFactorInternal;
        }

        public async Task CreateCustomerCreditor(List<CustomerCreditorInternal> dtos, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (CustomerCreditorInternal model in dtos)
            {
                DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
                dynamicParametersForBuySomething.Add("@Number_Of_Query", 3);
                dynamicParametersForBuySomething.Add("@Id", Guid.NewGuid().ToString());
                dynamicParametersForBuySomething.Add("@DateCreated", DateTime.Now);
                dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
                dynamicParametersForBuySomething.Add("@IsHide", "false");
                dynamicParametersForBuySomething.Add("@DateOfHiding", "");
                dynamicParametersForBuySomething.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@CustomerId", model.CustomerCreditor_CustomerId[counter].Replace(",", ""));
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(model.CustomerCreditor_Amount[counter].Replace(",", "")));
                dynamicParametersForBuySomething.Add("@Description", "ثبت بدهی");
                dynamicParametersForBuySomething.Add("@IsDebtor", true);
                dynamicParametersForBuySomething.Add("@IsCheckout", false);
                dynamicParametersForBuySomething.Add("@UserId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
                dynamicParametersForBuySomething.Add("@FirstExtraProperty", peykId);
                dynamicParametersForBuySomething.Add("@SecondExtraProperty", peykSettlementId);
                await _repository.InsertEntityAsync("CustomerDebtorORCreditorStoreProcedure", dynamicParametersForBuySomething);
                counter += 1;
            }
        }

        public async Task CreateCustomerDebtor(List<CustomerDebtInternal> dtos, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (CustomerDebtInternal model in dtos)
            {
                DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
                dynamicParametersForBuySomething.Add("@Number_Of_Query", 3);
                dynamicParametersForBuySomething.Add("@Id", Guid.NewGuid().ToString());
                dynamicParametersForBuySomething.Add("@DateCreated", DateTime.Now);
                dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
                dynamicParametersForBuySomething.Add("@IsHide", "false");
                dynamicParametersForBuySomething.Add("@DateOfHiding", "");
                dynamicParametersForBuySomething.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@CustomerId", model.CustomerDebt_CustomerId[counter].Replace(",", ""));
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(model.CustomerDebt_Amount[counter].Replace(",", "")));
                dynamicParametersForBuySomething.Add("@Description", "ثبت طلبکار شدن مشتری");
                dynamicParametersForBuySomething.Add("@IsDebtor", false);
                dynamicParametersForBuySomething.Add("@IsCheckout", false);
                dynamicParametersForBuySomething.Add("@UserId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
                dynamicParametersForBuySomething.Add("@FirstExtraProperty", peykId);
                dynamicParametersForBuySomething.Add("@SecondExtraProperty", peykSettlementId);
                await _repository.InsertEntityAsync("CustomerDebtorORCreditorStoreProcedure", dynamicParametersForBuySomething);
                counter += 1;
            }
        }
    }
}
