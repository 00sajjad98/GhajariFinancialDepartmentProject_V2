using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtReciveServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykDebtRecive;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Claims;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtReciveServices
{
    public class PeykDebtReciveService : IPeykDebtReciveService
    {
        private readonly IDapperGenericRepository<PeykDebtRecive> _repository;
        private readonly IDateTimeConverterService _dateTimeConverterService;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;

        public PeykDebtReciveService(IDapperGenericRepository<PeykDebtRecive> repository, IDateTimeConverterService dateTimeConverterService, IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _repository = repository;
            _dateTimeConverterService = dateTimeConverterService;
            _connectionString = connectionString.Value.DefaultConnection;
        }

        public async Task CreatePeykDebtRecive(PeykDebtReciveDto dto)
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
            dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(dto.AmountPayment.Replace(",", "")));
            dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now.Date));
            dynamicParametersForOnlinePayment.Add("@Description", $"دریافت بدهی از آقای {dto.PeykName}");
            await _repository.InsertEntityAsync("PeykDebtReciveStoreProcedure", dynamicParametersForOnlinePayment);
        }

        public async Task UpdatePeykDebtRecive(PeykDebtReciveDto dto)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    PeykDebtRecive model = DbConnection.QueryAsync<PeykDebtRecive>("PeykDebtReciveStoreProcedure",
                        param: new { @Number_Of_Query = 6, @PeykId = dto.PeykId, @DateCreated = DateTime.Now.Date }, commandType: CommandType.StoredProcedure).Result.Single();

                    DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
                    dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 4);
                    dynamicParametersForOnlinePayment.Add("@Id", model.Id);
                    dynamicParametersForOnlinePayment.Add("@DateCreated", model.DateCreated);
                    dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
                    dynamicParametersForOnlinePayment.Add("@IsHide", "false");
                    dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
                    dynamicParametersForOnlinePayment.Add("@CreatedDataBy", model.CreatedDataBy);
                    dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
                    dynamicParametersForOnlinePayment.Add("@PeykId", dto.PeykId);
                    dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(dto.AmountPayment.Replace(",", "")));
                    dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now.Date));
                    dynamicParametersForOnlinePayment.Add("@Description", $"دریافت بدهی از آقای {dto.PeykName}");
                    await _repository.UpdateEntityAsync("PeykDebtReciveStoreProcedure", dynamicParametersForOnlinePayment);


                }
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }
    }
}
