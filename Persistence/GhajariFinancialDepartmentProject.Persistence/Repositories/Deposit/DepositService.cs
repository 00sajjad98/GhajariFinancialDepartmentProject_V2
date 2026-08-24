using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.ComponentModel;
using System.Data;
using System.Security.Claims;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.Deposit
{
    public class DepositService : IDepositService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly IDapperGenericRepository<DepositPayment2> _depositPayment2Repository;
        private readonly IDateTimeConverterService _dateTimeConverter;

        public DepositService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<DepositPayment2> depositPayment2Repository, IDateTimeConverterService dateTimeConverter)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _depositPayment2Repository = depositPayment2Repository;
            _dateTimeConverter = dateTimeConverter;
        }


        public async Task<List<DepositPayment>> GetAllTodaysDepositToSamanBank()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<DepositPayment>("DepositPaymentStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task<List<DepositPayment2>> GetAllTodaysDeposit2SamanBank()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<DepositPayment2>("Deposit2StoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task CreateDeposit2Dto(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
            dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 3);
            dynamicParametersForOnlinePayment.Add("@Id", deposit2ToSamanBankDto.DepoId);
            dynamicParametersForOnlinePayment.Add("@DateCreated", DateTime.Now);
            dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForOnlinePayment.Add("@IsHide", "false");
            dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
            dynamicParametersForOnlinePayment.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment.Add("@Amount", Convert.ToInt64(deposit2ToSamanBankDto.Amount.Replace(",", "")));
            dynamicParametersForOnlinePayment.Add("@CustomerId", deposit2ToSamanBankDto.CustomerId);
            dynamicParametersForOnlinePayment.Add("@IsDepositToSamanBank", deposit2ToSamanBankDto.IsDepositToSamanBank);
            dynamicParametersForOnlinePayment.Add("@Description", deposit2ToSamanBankDto.Description);
            dynamicParametersForOnlinePayment.Add("@ReceptionId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
            await _depositPayment2Repository.InsertEntityAsync("Deposit2StoreProcedure", dynamicParametersForOnlinePayment);
        }

        public async Task DeleteDeposit2Dto(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            DepositPayment2 depositPayment2 = await _depositPayment2Repository.GetEntityByIdAsync<DepositPayment2>("Deposit2StoreProcedure",
                deposit2ToSamanBankDto.DepoId);

            DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
            dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 4);
            dynamicParametersForOnlinePayment.Add("@Id", depositPayment2.Id);
            dynamicParametersForOnlinePayment.Add("@DateCreated", depositPayment2.DateCreated);
            dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForOnlinePayment.Add("@IsHide", "True");
            dynamicParametersForOnlinePayment.Add("@DateOfHiding", DateTime.Now.Date);
            dynamicParametersForOnlinePayment.Add("@CreatedDataBy", depositPayment2.CreatedDataBy);
            dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment.Add("@Amount", Convert.ToInt64(deposit2ToSamanBankDto.Amount.Replace(",", "")));
            dynamicParametersForOnlinePayment.Add("@CustomerId", deposit2ToSamanBankDto.CustomerId);
            dynamicParametersForOnlinePayment.Add("@IsDepositToSamanBank", deposit2ToSamanBankDto.IsDepositToSamanBank);
            dynamicParametersForOnlinePayment.Add("@Description", deposit2ToSamanBankDto.Description);
            dynamicParametersForOnlinePayment.Add("@ReceptionId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
            await _depositPayment2Repository.UpdateEntityAsync("Deposit2StoreProcedure", dynamicParametersForOnlinePayment);
        }

        public async Task<DepositPayment2> ReturnDeposit2WithPersianDate(string id, List<CustomerDebtRecive> customerDebtRecives)
        {
            DepositPayment2 deposit = await _depositPayment2Repository.GetEntityByIdAsync<DepositPayment2>("Deposit2StoreProcedure", id);
            if (customerDebtRecives.Any(e => e.SecondExtraProperty == deposit.Id))
            {
                CustomerDebtRecive customerDebtRecive = customerDebtRecives.Single(e => e.SecondExtraProperty == deposit.Id);
                deposit.SecondExtraProperty = _dateTimeConverter.ConvertEnglishDateToPersianDate(customerDebtRecive.PersianDate);
            }

            return deposit;
        }

        public async Task EditDeposit2Dto(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            DepositPayment2 depositPayment2 = await _depositPayment2Repository.GetEntityByIdAsync<DepositPayment2>("Deposit2StoreProcedure",
                    deposit2ToSamanBankDto.DepoId);

            DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
            dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 4);
            dynamicParametersForOnlinePayment.Add("@Id", depositPayment2.Id);
            dynamicParametersForOnlinePayment.Add("@DateCreated", depositPayment2.DateCreated);
            dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForOnlinePayment.Add("@IsHide", "false");
            dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
            dynamicParametersForOnlinePayment.Add("@CreatedDataBy", depositPayment2.CreatedDataBy);
            dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment.Add("@Amount", Convert.ToInt64(deposit2ToSamanBankDto.Amount.Replace(",", "")));
            dynamicParametersForOnlinePayment.Add("@CustomerId", deposit2ToSamanBankDto.CustomerId);
            dynamicParametersForOnlinePayment.Add("@IsDepositToSamanBank", deposit2ToSamanBankDto.IsDepositToSamanBank);
            dynamicParametersForOnlinePayment.Add("@Description", deposit2ToSamanBankDto.Description);
            dynamicParametersForOnlinePayment.Add("@ReceptionId", "99884117-7a0e-4ff1-9cba-1eb0951d4be7");
            await _depositPayment2Repository.UpdateEntityAsync("Deposit2StoreProcedure", dynamicParametersForOnlinePayment);
        }
    }
}
