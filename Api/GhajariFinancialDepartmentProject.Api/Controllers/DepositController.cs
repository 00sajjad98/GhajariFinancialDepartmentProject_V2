using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CustomerDebtReciveService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.Deposit;
using GhajariFinancialDepartmentProject.Domain.DTOs.DepositToSamanBank;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using GhajariFinancialDepartmentProject.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GhajariFinancialDepartmentProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepositController : ControllerBase
    {
        #region Constructor

        private readonly IDepositService _depositService;
        private readonly ICustomerDebtReciveService _customerDebtReciveService;

        public DepositController(IDepositService depositService, ICustomerDebtReciveService customerDebtReciveService)
        {
            _depositService = depositService;
            _customerDebtReciveService = customerDebtReciveService;
        }

        #endregion

        #region [HTTP Get Index Method]

        public async Task<IActionResult> Index() => StatusCode(200, await _depositService.GetAllTodaysDeposit2SamanBank());

        #endregion

        #region [HTTP POST Create Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            if (deposit2ToSamanBankDto.HasDebtRecive && string.IsNullOrEmpty(deposit2ToSamanBankDto.PersianDate))
            {
                return StatusCode(400, "بهم نگفتی این دریافت بدهی برای چه تاریخی بوده.");
            }

            deposit2ToSamanBankDto.DepoId = Guid.NewGuid().ToString();

            if (deposit2ToSamanBankDto.HasDebtRecive && !string.IsNullOrEmpty(deposit2ToSamanBankDto.PersianDate))
            {
               await _customerDebtReciveService.CreateCustomerDebtRecive(deposit2ToSamanBankDto);
            }

            await _depositService.CreateDeposit2Dto(deposit2ToSamanBankDto);

            return StatusCode(200, deposit2ToSamanBankDto);
        }

        #endregion

        #region [HTTP Get Edit Method]

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(string id)
        {
            List<CustomerDebtRecive> listOfCustomerDebtRecives = await _customerDebtReciveService.GetCustomerDebtReciveForThisDate(DateTime.Now.Date);
            return StatusCode(200, await _depositService.ReturnDeposit2WithPersianDate(id, listOfCustomerDebtRecives));
        }

        #endregion

        #region [HTTP Post Edit Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            if (deposit2ToSamanBankDto.HasDebtRecive && string.IsNullOrEmpty(deposit2ToSamanBankDto.PersianDate))
            {
                return StatusCode(400, "بهم نگفتی این دریافت بدهی برای چه تاریخی بوده.");
            }

            if (deposit2ToSamanBankDto.HasDebtRecive && !string.IsNullOrEmpty(deposit2ToSamanBankDto.PersianDate))
            {
                await _customerDebtReciveService.EditCustomerDebtRecive(deposit2ToSamanBankDto);
            }

            await _depositService.EditDeposit2Dto(deposit2ToSamanBankDto);
            return StatusCode(200);
        }

        #endregion

        #region [HTTP Post Delete Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Deposit2toSamanBankDto deposit2ToSamanBankDto)
        {
            await _depositService.DeleteDeposit2Dto(deposit2ToSamanBankDto);
            return StatusCode(200);
        }

        #endregion
    }
}
