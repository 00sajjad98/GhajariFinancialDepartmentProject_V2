using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtReciveService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Data.Common;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerDebtReciveServices
{
    public class CustomerDebtReciveService : ICustomerDebtReciveService
    {
        private readonly IDapperGenericRepository<CustomerDebtPayment> _customerDebtPayment;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public CustomerDebtReciveService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<CustomerDebtPayment> customerDebtPayment)
        {
            _customerDebtPayment = customerDebtPayment;
            _connectionString = connectionString.Value.DefaultConnection;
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

        public async Task EditCustomerDebtRecive(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            CustomerDebtRecive customerDebtRecive = await FindCustomerDebtReciveByDepositId(deposit2ToSamanBankDto.DepoId);

            DynamicParameters dynamicParametersForOnlinePayment2 = new DynamicParameters();
            dynamicParametersForOnlinePayment2.Add("@Number_Of_Query", 4);
            dynamicParametersForOnlinePayment2.Add("@Id", customerDebtRecive.Id);
            dynamicParametersForOnlinePayment2.Add("@DateCreated",customerDebtRecive.DateCreated);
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
            dynamicParametersForOnlinePayment2.Add("@ThirdExtraProperty",deposit2ToSamanBankDto.Description);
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
    }
}
