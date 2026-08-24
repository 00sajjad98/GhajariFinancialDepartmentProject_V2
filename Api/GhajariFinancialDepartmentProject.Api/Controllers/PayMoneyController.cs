using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.DapperGeneric;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PayOrReciveMoneyServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.PayOrReciveMoney;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GhajariFinancialDepartmentProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayMoneyController : ControllerBase
    {
        private readonly IPayOrReciveMoneyService _payOrReciveMoneyService;
        private readonly IDapperGenericRepository<ReceivceOrPayMoney> _receivceDapperGenericRepository;

        public PayMoneyController(IPayOrReciveMoneyService payOrReciveMoneyService, IDapperGenericRepository<ReceivceOrPayMoney> receivceDapperGenericRepository)
        {
            _payOrReciveMoneyService = payOrReciveMoneyService;
            _receivceDapperGenericRepository = receivceDapperGenericRepository;
        }


        #region [HTTP Get Index Method]

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return StatusCode(200, await _payOrReciveMoneyService.GetAllPaysForToday());
        }


        #endregion

        #region [HTTP Post Create Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            return StatusCode(200, await _payOrReciveMoneyService.CreatePayMoney(payOrReciveMoneyDto));
        }

        #endregion

        #region [HTTP Get Edit Method]

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(string id)
        {
            return StatusCode(200, await _receivceDapperGenericRepository.GetEntityByIdAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", id));
        }

        #endregion

        #region [HTTP Post Edit Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            return StatusCode(200, await _payOrReciveMoneyService.EditPayMoney(payOrReciveMoneyDto));
        }

        #endregion

        #region [HTTP Post Delete Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            return StatusCode(200, await _payOrReciveMoneyService.DeletePayMoney(payOrReciveMoneyDto));
        }

        #endregion
    }
}
