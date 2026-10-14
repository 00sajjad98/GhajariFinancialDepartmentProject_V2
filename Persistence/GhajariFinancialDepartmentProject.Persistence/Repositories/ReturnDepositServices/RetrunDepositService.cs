using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.ReturnDepositService;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PayOrReciveMoney;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Data.Common;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.ReturnDepositServices
{
    public class RetrunDepositService:IReturnDepositServices
    {
        private readonly IDapperGenericRepository<ReturnDeposit> _repository;
        private readonly IPayOrReciveMoneyService _payOrReciveMoneyService;
        private readonly IDateTimeConverterService _dateTimeConverter;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public RetrunDepositService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<ReturnDeposit> repository, IPayOrReciveMoneyService payOrReciveMoneyService, IDateTimeConverterService dateTimeConverter)
        {
            _repository = repository;
            _payOrReciveMoneyService = payOrReciveMoneyService;
            _dateTimeConverter= dateTimeConverter;
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task CreateReturnDeposit(List<ReturnDepositInternal> dto, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (ReturnDepositInternal returnDepositInternal in dto)
            {
                var returndepositId = Guid.NewGuid().ToString();
                DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
                dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 3);
                dynamicParametersForOnlinePayment.Add("@Id", returndepositId);
                dynamicParametersForOnlinePayment.Add("@DateCreated", DateTime.Now);
                dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
                dynamicParametersForOnlinePayment.Add("@IsHide", "false");
                dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
                dynamicParametersForOnlinePayment.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForOnlinePayment.Add("@PeykId", peykId);
                dynamicParametersForOnlinePayment.Add("@SepidzId", 0);
                dynamicParametersForOnlinePayment.Add("@CustomerId",returnDepositInternal.ReturnDeposit_CustomerId[counter]);
                dynamicParametersForOnlinePayment.Add("@CustomerName", "مشتری قجری");
                dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(returnDepositInternal.ReturnDeposit_Amount[counter].Replace(",", "")));
                dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverter.ConvertEnglishDateToPersianDate(DateTime.Now));
                dynamicParametersForOnlinePayment.Add("@PaymentMethod", "recive");
                dynamicParametersForOnlinePayment.Add("@PeykSettlementId", peykSettlementId);
                await _repository.InsertEntityAsync("ReturnDepositStoreProcedure", dynamicParametersForOnlinePayment);
                await _payOrReciveMoneyService.CreatePayMoney(new PayOrReciveMoneyDto()
                {
                    AmountMoney = returnDepositInternal.ReturnDeposit_Amount[counter].Replace(",", ""),
                    PeykId = peykId,
                    ReturnDepositId = returndepositId,
                    Description =
                        $"برگشت بیعانه ی {returnDepositInternal.ReturnDeposit_CustomerId[counter].Replace(",", "")}"
                });
                counter += 1;
            }
        }

        public async Task UpdateReturnDeposit(List<ReturnDepositInternal> dto, string peykId, string peykSettlementId)
        {
            int counter = 0;
            foreach (ReturnDepositInternal returnDepositInternal in dto)
            {
                ReturnDeposit deposit = await findReturnDepositByPeykId(peykId, peykSettlementId);
                DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
                dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 4);
                dynamicParametersForOnlinePayment.Add("@Id", deposit.Id);
                dynamicParametersForOnlinePayment.Add("@DateCreated", deposit.DateCreated);
                dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
                dynamicParametersForOnlinePayment.Add("@IsHide", "false");
                dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
                dynamicParametersForOnlinePayment.Add("@CreatedDataBy", deposit.CreatedDataBy);
                dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                dynamicParametersForOnlinePayment.Add("@PeykId", peykId);
                dynamicParametersForOnlinePayment.Add("@SepidzId", 0);
                dynamicParametersForOnlinePayment.Add("@CustomerId", returnDepositInternal.ReturnDeposit_CustomerId[counter]);
                dynamicParametersForOnlinePayment.Add("@CustomerName", "مشتری قجری");
                dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(returnDepositInternal.ReturnDeposit_Amount[counter].Replace(",", "")));
                dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverter.ConvertEnglishDateToPersianDate(DateTime.Now));
                dynamicParametersForOnlinePayment.Add("@PaymentMethod", "recive");
                dynamicParametersForOnlinePayment.Add("@PeykSettlementId", peykSettlementId);
                await _repository.UpdateEntityAsync("ReturnDepositStoreProcedure", dynamicParametersForOnlinePayment);
                await _payOrReciveMoneyService.EditPayMoneyWithPeykId(new PayOrReciveMoneyDto()
                {
                    AmountMoney = returnDepositInternal.ReturnDeposit_Amount[counter].Replace(",", ""),
                    PeykId = peykId,
                    ReturnDepositId = deposit.Id,
                    Description =
                        $"برگشت بیعانه ی {returnDepositInternal.ReturnDeposit_CustomerId[counter]}"
                });
                counter += 1;
            }
        }


        private async Task<ReturnDeposit> findReturnDepositByPeykId(string peykId, string peykSettlementId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                 return DbConnection.QueryAsync<ReturnDeposit>("ReturnDepositStoreProcedure", param: new
                    {
                        @Number_Of_Query = 6,
                        @PeykId=peykId,
                        @PeykSettlementId = peykSettlementId,
                        @DateCreated = DateTime.Now.Date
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
