using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtPaymentServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykDebtPayment;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Security.Claims;
using GhajariFinancialDepartmentProject.Domain.DTOs.IOC;
using Microsoft.Extensions.Options;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtPaymentServices
{
    public class PeykDebtPaymentService : IPeykDebtPaymentService
    {
        private readonly IDapperGenericRepository<PeykDebtPayment> _repository;
        private readonly IDateTimeConverterService _dateTimeConverterService;
        private IDbConnection DbConnection { get; set; }
        private readonly string _connectionString;


        public PeykDebtPaymentService(IDapperGenericRepository<PeykDebtPayment> repository, IDateTimeConverterService dateTimeConverterService, IOptions<ConnectionStringModelForIOC> connectionString)
        {
            _repository = repository;
            _dateTimeConverterService = dateTimeConverterService;
        }
        public async Task CreatePeykDebtPayment(PeykDebtPaymentDto dto)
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
            dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now));
            dynamicParametersForOnlinePayment.Add("@Description", $"پرداخت بدهی به آقای {dto.PeykName}");
            await _repository.InsertEntityAsync("PeykDebtPaymentStoreProcedure", dynamicParametersForOnlinePayment);
        }

        public async Task UpdatePeykDebtPayment(PeykDebtPaymentDto dto)
        {
            PeykDebtPayment peykdebt =
                await _repository.GetEntityByIdAsync<PeykDebtPayment>("PeykDebtPaymentStoreProcedure", dto.PeykDebtPaymentId);

            DynamicParameters dynamicParametersForOnlinePayment = new DynamicParameters();
            dynamicParametersForOnlinePayment.Add("@Number_Of_Query", 4);
            dynamicParametersForOnlinePayment.Add("@Id", peykdebt.Id);
            dynamicParametersForOnlinePayment.Add("@DateCreated", peykdebt.DateCreated);
            dynamicParametersForOnlinePayment.Add("@DateModified", DateTime.Now);
            dynamicParametersForOnlinePayment.Add("@IsHide", "false");
            dynamicParametersForOnlinePayment.Add("@DateOfHiding", "");
            dynamicParametersForOnlinePayment.Add("@CreatedDataBy", peykdebt.CreatedDataBy);
            dynamicParametersForOnlinePayment.Add("@ModifiedDataBy", (string.IsNullOrEmpty(ClaimsPrincipal.Current.Identity.Name)) ? "NotRegisterUser" : ClaimsPrincipal.Current.Identity.Name);
            dynamicParametersForOnlinePayment.Add("@PeykId", dto.PeykId);
            dynamicParametersForOnlinePayment.Add("@AmountPayment", Convert.ToInt64(dto.AmountPayment.Replace(",", "")));
            dynamicParametersForOnlinePayment.Add("@PersianDate", _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now));
            dynamicParametersForOnlinePayment.Add("@Description", $"پرداخت بدهی به آقای {dto.PeykName}");
            await _repository.UpdateEntityAsync("PeykDebtPaymentStoreProcedure", dynamicParametersForOnlinePayment);
        }

        private async Task<PeykDebtPayment> FindPeykDebtPaymentWithPeykId(string peykId)
        {
            try
            {
                using (DbConnection = new SqlConnection(_connectionString))
                {
                    return DbConnection.QueryAsync<PeykDebtPayment>("PeykDebtPaymentStoreProcedure", param: new
                    {
                        @Number_Of_Query = 6,
                        @PeykId = peykId,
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
