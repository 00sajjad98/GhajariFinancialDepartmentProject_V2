using System.Security.Claims;
using Dapper;
using GhajariFinancialDepartmentProject.Application.Contracts.Infrastructure;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykDebtPaymentServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykDebtPayment;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;

namespace GhajariFinancialDepartmentProject.Persistence.Repositories.PeykDebtPaymentServices
{
    public class PeykDebtPaymentService : IPeykDebtPaymentService
    {
        private readonly IDapperGenericRepository<PeykDebtPayment> _repository;
        private readonly IDateTimeConverterService _dateTimeConverterService;

        public PeykDebtPaymentService(IDapperGenericRepository<PeykDebtPayment> repository, IDateTimeConverterService dateTimeConverterService)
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
    }
}
