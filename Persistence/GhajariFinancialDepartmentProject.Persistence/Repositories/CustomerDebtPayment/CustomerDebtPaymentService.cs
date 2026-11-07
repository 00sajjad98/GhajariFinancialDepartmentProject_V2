using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtPaymentServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.CustomerDebtPayment
{
    public class CustomerDebtPaymentService : ICustomerDebtPaymentService
    {
        private readonly IDapperGenericRepository<Domain.Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment> _customerDebtPayment;
        private readonly IDateTimeConverterService _dateTimeConverterService;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public CustomerDebtPaymentService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<Domain.Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment> customerDebtPayment, IDateTimeConverterService dateTimeConverterService)
        {
            _customerDebtPayment = customerDebtPayment;
            _connectionString = connectionString.Value.DefaultConnection;
            _dateTimeConverterService = dateTimeConverterService;
        }


        public async Task CreateCustomerDebtPayment(PayMoneyInternal dto, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (string payMoneyInternal in dto.PayMoney_CustomerId)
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
                dynamicParametersForOnlinePayment.Add("@CustomerId", dto.PayMoney_CustomerId[counter]);
                dynamicParametersForOnlinePayment.Add("@CustomerName", "user");
                dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(dto.PayMoney_Amount[counter]));
                dynamicParametersForOnlinePayment.Add("@PersianDate", DateTime.Now.Date);
                dynamicParametersForOnlinePayment.Add("@PaymentMethod", "recive");
                dynamicParametersForOnlinePayment.Add("@PeykSettlementId", peykSettlementId);
                dynamicParametersForOnlinePayment.Add("@FirstExtraProperty", dto.PayMoney_Description[counter]);
                await _customerDebtPayment.InsertEntityAsync("CustomerDebtPaymentStoreProcedure", dynamicParametersForOnlinePayment);
                counter += 1;
            }
        }

        public async Task UpdateCustomerDebtPayment(PayMoneyInternal dto, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (string payMoneyInternal in dto.PayMoney_CustomerId)
            {
                Domain.Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment customreDebtPayment =
                    await FindByPeykId(peykId, peykSettlementId);

                DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
                dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 4);
                dynamicParametersForOnlinePayment.Add("@Id", customreDebtPayment.Id);
                dynamicParametersForOnlinePayment.Add("@DateCreated", customreDebtPayment.DateCreated);
                dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
                dynamicParametersForOnlinePayment.Add("@IsHide", "false");
                dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
                dynamicParametersForOnlinePayment.Add("@CreatedDataBy", customreDebtPayment.CreatedDataBy);
                dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForOnlinePayment.Add("@PeykId", peykId);
                dynamicParametersForOnlinePayment.Add("@SepidzId", 0);
                dynamicParametersForOnlinePayment.Add("@CustomerId", dto.PayMoney_CustomerId[counter]);
                dynamicParametersForOnlinePayment.Add("@CustomerName", "user");
                dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(dto.PayMoney_Amount[counter]));
                dynamicParametersForOnlinePayment.Add("@PersianDate", customreDebtPayment.PersianDate);
                dynamicParametersForOnlinePayment.Add("@PaymentMethod", "recive");
                dynamicParametersForOnlinePayment.Add("@PeykSettlementId", peykSettlementId);
                dynamicParametersForOnlinePayment.Add("@FirstExtraProperty", dto.PayMoney_Description[counter]);
                await _customerDebtPayment.UpdateEntityAsync("CustomerDebtPaymentStoreProcedure", dynamicParametersForOnlinePayment);
                counter += 1;
            }
        }

        private async Task<Domain.Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment> FindByPeykId(
            string peykId, string peykSettlementId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<Domain.Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment>("CustomerDebtPaymentStoreProcedure", param: new
                    {
                        @Number_Of_Query = 7,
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

        public async Task<List<Domain.Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment>> GetAllCustomerDebtPaymentForThisDate(DateTime date)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<Domain.Entitites.GhajariFinancialDepartmentEntities.CustomerDebtPayment>("CustomerDebtPaymentStoreProcedure", param: new
                    {
                        @Number_Of_Query = 8,
                        @DateCreated = date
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
