using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerCreditorOrDebtorServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Persistence.StoreProcedures.CustomerDebtorORCreditorStoreProcedure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerCreditorOrDebtorServices
{
    public class CustomerCreditorOrDebtorService : ICustomerCreditorOrDebtorService
    {
        private readonly IDapperGenericRepository<CustomerCreditorOrDebtor> _repository;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public CustomerCreditorOrDebtorService(IDapperGenericRepository<CustomerCreditorOrDebtor> repository, IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _repository = repository;
            _connectionString = connectionString.Value.DefaultConnection;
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

        public async Task<PersonalityFactorInternal> UpdateCustomerCreditorOrDebtor(PersonalityFactorInternal personalityFactorInternal, string peykId,
            string peykSettlementId, string personalId)
        {
            CustomerCreditorOrDebtor customer = await FindCustomerCreditorOrDebtorByPersonalityFactorId(personalId, peykId, peykSettlementId);
            DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
            dynamicParametersForBuySomething.Add("@Number_Of_Query", 4);
            dynamicParametersForBuySomething.Add("@Id", customer.Id);
            dynamicParametersForBuySomething.Add("@DateCreated", customer.DateCreated);
            dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
            dynamicParametersForBuySomething.Add("@IsHide", "false");
            dynamicParametersForBuySomething.Add("@DateOfHiding", "");
            dynamicParametersForBuySomething.Add("@CreatedDataBy", customer.CreatedDataBy);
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
            await _repository.UpdateEntityAsync("CustomerDebtorORCreditorStoreProcedure", dynamicParametersForBuySomething);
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
        public async Task UpdateCustomerCreditor(List<CustomerCreditorInternal> dtos, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (CustomerCreditorInternal model in dtos)
            {
                CustomerCreditorOrDebtor findedModel = FindByPeykIdAnbPeykSettlementId(peykId, peykSettlementId, true);
                DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
                dynamicParametersForBuySomething.Add("@Number_Of_Query", 4);
                dynamicParametersForBuySomething.Add("@Id", findedModel.Id);
                dynamicParametersForBuySomething.Add("@DateCreated", findedModel.DateCreated);
                dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
                dynamicParametersForBuySomething.Add("@IsHide", "false");
                dynamicParametersForBuySomething.Add("@DateOfHiding", "");
                dynamicParametersForBuySomething.Add("@CreatedDataBy", findedModel.CreatedDataBy);
                dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@CustomerId", model.CustomerCreditor_CustomerId[counter].Replace(",", ""));
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(model.CustomerCreditor_Amount[counter].Replace(",", "")));
                dynamicParametersForBuySomething.Add("@Description", "ثبت بدهی");
                dynamicParametersForBuySomething.Add("@IsDebtor", true);
                dynamicParametersForBuySomething.Add("@IsCheckout", false);
                dynamicParametersForBuySomething.Add("@UserId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
                dynamicParametersForBuySomething.Add("@FirstExtraProperty", peykId);
                dynamicParametersForBuySomething.Add("@SecondExtraProperty", peykSettlementId);
                await _repository.UpdateEntityAsync("CustomerDebtorORCreditorStoreProcedure", dynamicParametersForBuySomething);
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
        public async Task UpdateCustomerDebtor(List<CustomerDebtInternal> dtos, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (CustomerDebtInternal model in dtos)
            {
                CustomerCreditorOrDebtor findedModel = FindByPeykIdAnbPeykSettlementId(peykId, peykSettlementId, false);
                DynamicParameters dynamicParametersForBuySomething = new DynamicParameters();
                dynamicParametersForBuySomething.Add("@Number_Of_Query", 4);
                dynamicParametersForBuySomething.Add("@Id", findedModel.Id);
                dynamicParametersForBuySomething.Add("@DateCreated",findedModel.DateCreated);
                dynamicParametersForBuySomething.Add("@DateModified", DateTime.Now);
                dynamicParametersForBuySomething.Add("@IsHide", "false");
                dynamicParametersForBuySomething.Add("@DateOfHiding", "");
                dynamicParametersForBuySomething.Add("@CreatedDataBy", findedModel.CreatedDataBy);
                dynamicParametersForBuySomething.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForBuySomething.Add("@CustomerId", model.CustomerDebt_CustomerId[counter].Replace(",", ""));
                dynamicParametersForBuySomething.Add("@Amount", Convert.ToInt64(model.CustomerDebt_Amount[counter].Replace(",", "")));
                dynamicParametersForBuySomething.Add("@Description", "ثبت طلبکار شدن مشتری");
                dynamicParametersForBuySomething.Add("@IsDebtor", false);
                dynamicParametersForBuySomething.Add("@IsCheckout", false);
                dynamicParametersForBuySomething.Add("@UserId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
                dynamicParametersForBuySomething.Add("@FirstExtraProperty", peykId);
                dynamicParametersForBuySomething.Add("@SecondExtraProperty", peykSettlementId);
                await _repository.UpdateEntityAsync("CustomerDebtorORCreditorStoreProcedure", dynamicParametersForBuySomething);
                counter += 1;
            }
        }
        public async Task<CustomerCreditorOrDebtor> FindCustomerCreditorOrDebtorByPersonalityFactorId(string personalityFactorId,string peykId,string peyksettlementId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return  DbConnection.QueryAsync<CustomerCreditorOrDebtor>("CustomerDebtorORCreditorStoreProcedure", 
                        param: new { @FirstExtraProperty = peykId , @SecondExtraProperty = peyksettlementId, @ThirdExtraProperty = personalityFactorId }, 
                        commandType: CommandType.StoredProcedure).Result.Single();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        private CustomerCreditorOrDebtor FindByPeykIdAnbPeykSettlementId(string peykId, string peykSettlementId,bool isDebtor)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                   return DbConnection.QueryAsync<CustomerCreditorOrDebtor>("CustomerDebtorORCreditorStoreProcedure", param: new
                   {
                       @Number_Of_Query = 6,
                       @FirstExtraProperty = peykId,
                       @SecondExtraProperty = peykSettlementId,
                       @IsDebtor = isDebtor
                   }, commandType: CommandType.StoredProcedure).Result.Single();
                    
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<CustomerCreditorOrDebtor>> GetAllCustomerCreditorOrDebtorForThisDate(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<CustomerCreditorOrDebtor>("CustomerDebtorORCreditorStoreProcedure", param: new
                    {
                        @Number_Of_Query = 8,
                        @DateCreated = date,
                    }, commandType: CommandType.StoredProcedure).Result.ToList();

                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
