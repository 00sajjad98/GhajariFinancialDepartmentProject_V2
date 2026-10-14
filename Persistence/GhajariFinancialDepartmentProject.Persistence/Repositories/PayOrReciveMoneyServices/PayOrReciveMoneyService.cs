using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;
using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Domain.DTOs.PayOrReciveMoney;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PayOrReciveMoneyServices
{
    public class PayOrReciveMoneyService : IPayOrReciveMoneyService
    {
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;
        private readonly IDapperGenericRepository<ReceivceOrPayMoney> _receivceOrPayMoneyRepository;
        private readonly IDateTimeConverterService _dateTimeConverter;


        public PayOrReciveMoneyService(IOptions<ConnectionStringModelForIOC> connectionString, IDapperGenericRepository<ReceivceOrPayMoney> receivceOrPayMoneyRepository, IDateTimeConverterService dateTimeConverter)
        {
            _connectionString = connectionString.Value.DefaultConnection;
            _receivceOrPayMoneyRepository = receivceOrPayMoneyRepository;
            _dateTimeConverter = dateTimeConverter;
        }


        public async Task<List<ReceivceOrPayMoney>> GetAllPaysForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var time = DateTime.Now.ToString("yyyy-MM-dd");
                    return DbConnection.QueryAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", param: new { @Number_Of_Query = 6, @DateCreated = time }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
        public async Task<PayOrReciveMoneyDto> CreatePayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 3);
            dynamicParametersForDepositPayment.Add("@Id", Guid.NewGuid().ToString());
            dynamicParametersForDepositPayment.Add("@DateCreated", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "false");
            dynamicParametersForDepositPayment.Add("@DateOfHiding", "");
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney", Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description", payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate",_dateTimeConverter.ConvertEnglishDateToPersianDate(DateTime.Now));
            dynamicParametersForDepositPayment.Add("@IsRecive", false);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty", payOrReciveMoneyDto.IsCashe);
            dynamicParametersForDepositPayment.Add("@FourthExtraProperty", payOrReciveMoneyDto.PeykId);
            await _receivceOrPayMoneyRepository.InsertEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }
        public async Task<PayOrReciveMoneyDto> EditPayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            ReceivceOrPayMoney pay = await _receivceOrPayMoneyRepository.GetEntityByIdAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", payOrReciveMoneyDto.PayId);
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 4);
            dynamicParametersForDepositPayment.Add("@Id", pay.Id);
            dynamicParametersForDepositPayment.Add("@DateCreated", pay.DateCreated);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "false");
            dynamicParametersForDepositPayment.Add("@DateOfHiding", "");
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", pay.CreatedDataBy);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney", Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description", payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate", pay.PersianDate);
            dynamicParametersForDepositPayment.Add("@IsRecive", false);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty", payOrReciveMoneyDto.IsCashe);
            dynamicParametersForDepositPayment.Add("@FourthExtraProperty", payOrReciveMoneyDto.PeykId);
            if (!string.IsNullOrEmpty(payOrReciveMoneyDto.PeykId) && !string.IsNullOrEmpty(payOrReciveMoneyDto.ReturnDepositId))
            {
                dynamicParametersForDepositPayment.Add("@SecondExtraProperty", payOrReciveMoneyDto.IsCashe);
                dynamicParametersForDepositPayment.Add("@ThirdExtraProperty", payOrReciveMoneyDto.IsCashe);
            }
            await _receivceOrPayMoneyRepository.UpdateEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }
        public async Task<PayOrReciveMoneyDto> EditPayMoneyWithPeykId(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {

            ReceivceOrPayMoney pay = await PayMoneyFindByPeykId(payOrReciveMoneyDto.PeykId);
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 4);
            dynamicParametersForDepositPayment.Add("@Id", pay.Id);
            dynamicParametersForDepositPayment.Add("@DateCreated", pay.DateCreated);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "false");
            dynamicParametersForDepositPayment.Add("@DateOfHiding", "");
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", pay.CreatedDataBy);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney", Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description", payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate", pay.PersianDate);
            dynamicParametersForDepositPayment.Add("@IsRecive", false);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty", payOrReciveMoneyDto.IsCashe);
            dynamicParametersForDepositPayment.Add("@FourthExtraProperty", payOrReciveMoneyDto.PeykId);

            if (!string.IsNullOrEmpty(payOrReciveMoneyDto.PeykId) && !string.IsNullOrEmpty(payOrReciveMoneyDto.ReturnDepositId))
            {
                dynamicParametersForDepositPayment.Add("@SecondExtraProperty", payOrReciveMoneyDto.IsCashe);
                dynamicParametersForDepositPayment.Add("@ThirdExtraProperty", payOrReciveMoneyDto.IsCashe);
            }
            await _receivceOrPayMoneyRepository.UpdateEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }
        public async Task<PayOrReciveMoneyDto> DeletePayMoney(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            ReceivceOrPayMoney pay = await _receivceOrPayMoneyRepository.GetEntityByIdAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", payOrReciveMoneyDto.PayId);
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 4);
            dynamicParametersForDepositPayment.Add("@Id", pay.Id);
            dynamicParametersForDepositPayment.Add("@DateCreated", pay.DateCreated);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "True");
            dynamicParametersForDepositPayment.Add("@DateOfHiding", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", pay.CreatedDataBy);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney", Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description", payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate", pay.PersianDate);
            dynamicParametersForDepositPayment.Add("@IsRecive", false);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty", payOrReciveMoneyDto.IsCashe);
            if (!string.IsNullOrEmpty(payOrReciveMoneyDto.PeykId) && !string.IsNullOrEmpty(payOrReciveMoneyDto.ReturnDepositId))
            {
                dynamicParametersForDepositPayment.Add("@SecondExtraProperty", payOrReciveMoneyDto.IsCashe);
                dynamicParametersForDepositPayment.Add("@ThirdExtraProperty", payOrReciveMoneyDto.IsCashe);
            }
            await _receivceOrPayMoneyRepository.UpdateEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }

        public async Task<List<ReceivceOrPayMoney>> GetAllRecivesForToday()
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    var time = DateTime.Now.ToString("yyyy-MM-dd");
                    return DbConnection.QueryAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", param: new { @Number_Of_Query = 7, @DateCreated = time }, commandType: CommandType.StoredProcedure).Result.ToList();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
        public async Task<PayOrReciveMoneyDto> CreateReciveMoney(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 3);
            dynamicParametersForDepositPayment.Add("@Id", Guid.NewGuid().ToString());
            dynamicParametersForDepositPayment.Add("@DateCreated", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "false");
            dynamicParametersForDepositPayment.Add("@DateOfHiding", "");
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney",Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description",payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate", _dateTimeConverter.ConvertEnglishDateToPersianDate(DateTime.Now));
            dynamicParametersForDepositPayment.Add("@IsRecive", true);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty",payOrReciveMoneyDto.IsCashe);
            await _receivceOrPayMoneyRepository.InsertEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }
        public async Task<PayOrReciveMoneyDto> EditReciveMoney(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            ReceivceOrPayMoney receivce = await _receivceOrPayMoneyRepository.GetEntityByIdAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", payOrReciveMoneyDto.PayId);
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 4);
            dynamicParametersForDepositPayment.Add("@Id", receivce.Id);
            dynamicParametersForDepositPayment.Add("@DateCreated", receivce.DateCreated);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "false");
            dynamicParametersForDepositPayment.Add("@DateOfHiding", "");
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", receivce.CreatedDataBy);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney", Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description",payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate", receivce.PersianDate);
            dynamicParametersForDepositPayment.Add("@IsRecive", true);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty", payOrReciveMoneyDto.IsCashe);
            await _receivceOrPayMoneyRepository.UpdateEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }
        public async Task<PayOrReciveMoneyDto> EditReciveMoneyWithPeykId(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {

            ReceivceOrPayMoney pay = await ReciveMoneyFindByPeykId(payOrReciveMoneyDto.PeykId);
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 4);
            dynamicParametersForDepositPayment.Add("@Id", pay.Id);
            dynamicParametersForDepositPayment.Add("@DateCreated", pay.DateCreated);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "false");
            dynamicParametersForDepositPayment.Add("@DateOfHiding", "");
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", pay.CreatedDataBy);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney", Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description", payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate", pay.PersianDate);
            dynamicParametersForDepositPayment.Add("@IsRecive", true);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty", payOrReciveMoneyDto.IsCashe);
            dynamicParametersForDepositPayment.Add("@FourthExtraProperty", payOrReciveMoneyDto.PeykId);

            if (!string.IsNullOrEmpty(payOrReciveMoneyDto.PeykId) && !string.IsNullOrEmpty(payOrReciveMoneyDto.ReturnDepositId))
            {
                dynamicParametersForDepositPayment.Add("@SecondExtraProperty", payOrReciveMoneyDto.IsCashe);
                dynamicParametersForDepositPayment.Add("@ThirdExtraProperty", payOrReciveMoneyDto.IsCashe);
            }
            await _receivceOrPayMoneyRepository.UpdateEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }
        public async Task<PayOrReciveMoneyDto> DeleteReciveMoney(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            ReceivceOrPayMoney receivce = await _receivceOrPayMoneyRepository.GetEntityByIdAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", payOrReciveMoneyDto.PayId);
            DynamicParameters dynamicParametersForDepositPayment = new DynamicParameters();
            dynamicParametersForDepositPayment.Add("@Number_Of_Query", 4);
            dynamicParametersForDepositPayment.Add("@Id", receivce.Id);
            dynamicParametersForDepositPayment.Add("@DateCreated", receivce.DateCreated);
            dynamicParametersForDepositPayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForDepositPayment.Add("@IsHide", "True");
            dynamicParametersForDepositPayment.Add("@DateOfHiding",DateTime.Now);
            dynamicParametersForDepositPayment.Add("@CreatedDataBy", receivce.CreatedDataBy);
            dynamicParametersForDepositPayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForDepositPayment.Add("@AmountMoney", Convert.ToInt64(payOrReciveMoneyDto.AmountMoney.Replace(",", "")));
            dynamicParametersForDepositPayment.Add("@Description", payOrReciveMoneyDto.Description);
            dynamicParametersForDepositPayment.Add("@PersianDate", receivce.PersianDate);
            dynamicParametersForDepositPayment.Add("@IsRecive", true);
            dynamicParametersForDepositPayment.Add("@FirstExtraProperty", payOrReciveMoneyDto.IsCashe);
            await _receivceOrPayMoneyRepository.UpdateEntityAsync("ReciveOrPayMoneyStoreProcedure", dynamicParametersForDepositPayment);
            return payOrReciveMoneyDto;
        }


        private async Task<ReceivceOrPayMoney> PayMoneyFindByPeykId(string peykId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", param: new
                    {
                        @Number_Of_Query = 8 , 
                        @DateCreated =DateTime.Now.Date,
                        @FourthExtraProperty = peykId
                    }, commandType: CommandType.StoredProcedure).Result.Single();
                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
        private async Task<ReceivceOrPayMoney> ReciveMoneyFindByPeykId(string peykId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", param: new
                    {
                        @Number_Of_Query = 9,
                        @DateCreated = DateTime.Now.Date,
                        @FourthExtraProperty = peykId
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