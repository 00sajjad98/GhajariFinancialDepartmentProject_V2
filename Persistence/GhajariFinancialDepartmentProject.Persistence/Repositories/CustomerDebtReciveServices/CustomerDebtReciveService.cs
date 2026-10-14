using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtReciveService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerDebtReciveServices
{
    public class CustomerDebtReciveService : ICustomerDebtReciveService
    {
        private readonly IDapperGenericRepository<CustomerDebtRecive> _customerDebtPayment;
        private readonly IDateTimeConverterService _dateTimeConverterService;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public CustomerDebtReciveService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<CustomerDebtRecive> customerDebtPayment, IDateTimeConverterService dateTimeConverterService)
        {
            _customerDebtPayment = customerDebtPayment;
            _connectionString = connectionString.Value.DefaultConnection;
            _dateTimeConverterService = dateTimeConverterService;
        }

        public async Task CreateCustomerDebtRecive(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            DynamicParameters dynamicParametersForOnlinePayment2 = new DynamicParameters();
            dynamicParametersForOnlinePayment2.Add("@Number_Of_Query", 3);
            dynamicParametersForOnlinePayment2.Add("@Id", Guid.NewGuid().ToString());
            dynamicParametersForOnlinePayment2.Add("@DateCreated", DateTime.Now);
            dynamicParametersForOnlinePayment2.Add("@DateModified", DateTime.Now);
            dynamicParametersForOnlinePayment2.Add("@IsHide", "false");
            dynamicParametersForOnlinePayment2.Add("@DateOfHiding", "");
            dynamicParametersForOnlinePayment2.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment2.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment2.Add("@PeykId", null);
            dynamicParametersForOnlinePayment2.Add("@SepidzId", 0);
            dynamicParametersForOnlinePayment2.Add("@CustomerId", deposit2ToSamanBankDto.CustomerId.ToString());
            dynamicParametersForOnlinePayment2.Add("@CustomerName", "none");
            dynamicParametersForOnlinePayment2.Add("@AmountPayment", Convert.ToInt64(deposit2ToSamanBankDto.Amount.Replace(",", "")));
            dynamicParametersForOnlinePayment2.Add("@PersianDate", DateTime.Now.Date);
            dynamicParametersForOnlinePayment2.Add("@PaymentMethod", "online , this one is deposit");
            dynamicParametersForOnlinePayment2.Add("@PeykSettlementId", null);
            dynamicParametersForOnlinePayment2.Add("@FirstExtraProperty", deposit2ToSamanBankDto.PersianDate);
            dynamicParametersForOnlinePayment2.Add("@SecondExtraProperty", deposit2ToSamanBankDto.DepoId);
            dynamicParametersForOnlinePayment2.Add("@ThirdExtraProperty", deposit2ToSamanBankDto);
            await _customerDebtPayment.InsertEntityAsync("CustomerDebtReciveStoreProcedure", dynamicParametersForOnlinePayment2);
        }

        public async Task<List<CustomerDebtRecive>> GetCustomerDebtReciveForThisDate(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<CustomerDebtRecive>("CustomerDebtReciveStoreProcedure", param: new { @Number_Of_Query = 7, @DateCreated = date }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public async Task CreateCustomerDebtReciveFromPeykSettlement(ReciveMoneyInternal dto, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (string customerId in dto.ReviceMoney_CustomerId)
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
                dynamicParametersForOnlinePayment.Add("@PeykId", peykId);
                dynamicParametersForOnlinePayment.Add("@SepidzId", 0);
                dynamicParametersForOnlinePayment.Add("@CustomerId", dto.ReviceMoney_CustomerId[counter]);
                dynamicParametersForOnlinePayment.Add("@CustomerName", "User");
                dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(dto.ReviceMoney_Amount[counter].Replace(",", "")));
                dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now));
                dynamicParametersForOnlinePayment.Add("@PaymentMethod", "recive");
                dynamicParametersForOnlinePayment.Add("@PeykSettlementId", peykSettlementId);
                dynamicParametersForOnlinePayment.Add("@FirstExtraProperty", dto.ReviceMoney_Description[counter]);
                await _customerDebtPayment.InsertEntityAsync("CustomerDebtReciveStoreProcedure", dynamicParametersForOnlinePayment);
                counter += 1;
            }
        }

        public async Task UpdateCustomerDebtReciveFromPeykSettlement(ReciveMoneyInternal dto, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (string customerId in dto.ReviceMoney_CustomerId)
            {
                CustomerDebtRecive cusotmerDebtRecive = await FindCustomerDebtReciveByPeykId(peykId, peykSettlementId);
                DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
                dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 4);
                dynamicParametersForOnlinePayment.Add("@Id", cusotmerDebtRecive.Id);
                dynamicParametersForOnlinePayment.Add("@DateCreated", cusotmerDebtRecive.DateCreated);
                dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
                dynamicParametersForOnlinePayment.Add("@IsHide", "false");
                dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
                dynamicParametersForOnlinePayment.Add("@CreatedDataBy", cusotmerDebtRecive.CreatedDataBy);
                dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForOnlinePayment.Add("@PeykId", peykId);
                dynamicParametersForOnlinePayment.Add("@SepidzId", 0);
                dynamicParametersForOnlinePayment.Add("@CustomerId", dto.ReviceMoney_CustomerId[counter]);
                dynamicParametersForOnlinePayment.Add("@CustomerName", "User");
                dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(dto.ReviceMoney_Amount[counter].Replace(",", "")));
                dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now));
                dynamicParametersForOnlinePayment.Add("@PaymentMethod", "recive");
                dynamicParametersForOnlinePayment.Add("@PeykSettlementId", peykSettlementId);
                dynamicParametersForOnlinePayment.Add("@FirstExtraProperty", dto.ReviceMoney_Description[counter]);
                await _customerDebtPayment.UpdateEntityAsync("CustomerDebtReciveStoreProcedure", dynamicParametersForOnlinePayment);
                counter += 1;
            }
        }

        public async Task EditCustomerDebtRecive(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            CustomerDebtRecive customerDebtRecive = await FindCustomerDebtReciveByDepositId(deposit2ToSamanBankDto.DepoId);

            DynamicParameters dynamicParametersForOnlinePayment2 = new DynamicParameters();
            dynamicParametersForOnlinePayment2.Add("@Number_Of_Query", 4);
            dynamicParametersForOnlinePayment2.Add("@Id", customerDebtRecive.Id);
            dynamicParametersForOnlinePayment2.Add("@DateCreated", customerDebtRecive.DateCreated);
            dynamicParametersForOnlinePayment2.Add("@DateModified", DateTime.Now);
            dynamicParametersForOnlinePayment2.Add("@IsHide", "false");
            dynamicParametersForOnlinePayment2.Add("@DateOfHiding", "");
            dynamicParametersForOnlinePayment2.Add("@CreatedDataBy", customerDebtRecive.CreatedDataBy);
            dynamicParametersForOnlinePayment2.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment2.Add("@PeykId", null);
            dynamicParametersForOnlinePayment2.Add("@SepidzId", 0);
            dynamicParametersForOnlinePayment2.Add("@CustomerId", deposit2ToSamanBankDto.CustomerId.ToString());
            dynamicParametersForOnlinePayment2.Add("@CustomerName", "none");
            dynamicParametersForOnlinePayment2.Add("@AmountPayment", Convert.ToInt64(deposit2ToSamanBankDto.Amount.Replace(",", "")));
            dynamicParametersForOnlinePayment2.Add("@PersianDate", DateTime.Now.Date);
            dynamicParametersForOnlinePayment2.Add("@PaymentMethod", "online , this one is deposit");
            dynamicParametersForOnlinePayment2.Add("@PeykSettlementId", null);
            dynamicParametersForOnlinePayment2.Add("@FirstExtraProperty", deposit2ToSamanBankDto.PersianDate);
            dynamicParametersForOnlinePayment2.Add("@SecondExtraProperty", deposit2ToSamanBankDto.DepoId);
            dynamicParametersForOnlinePayment2.Add("@ThirdExtraProperty", deposit2ToSamanBankDto.Description);
            await _customerDebtPayment.UpdateEntityAsync("CustomerDebtReciveStoreProcedure", dynamicParametersForOnlinePayment2);
        }

        public async Task<CustomerDebtRecive> FindCustomerDebtReciveByDepositId(string depositId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<CustomerDebtRecive>("CustomerDebtReciveStoreProcedure", param: new { @Number_Of_Query = 8, SecondExtraProperty = depositId }, commandType: CommandType.StoredProcedure).Result.Single();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        private async Task<CustomerDebtRecive> FindCustomerDebtReciveByPeykId(string peykId, string peykSettlementId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<CustomerDebtRecive>("CustomerDebtReciveStoreProcedure", param: new
                    {
                        @Number_Of_Query = 9,
                        @PeykId = peykId,
                        @PeykSettlementId = peykSettlementId
                    }, commandType: CommandType.StoredProcedure).Result.Single();
                  
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }


    }
}
