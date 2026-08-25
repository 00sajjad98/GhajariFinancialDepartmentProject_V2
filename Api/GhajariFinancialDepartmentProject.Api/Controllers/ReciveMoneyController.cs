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
    public class ReciveMoneyController : ControllerBase
    {
        #region Constructor

        private readonly IPayOrReciveMoneyService _payOrReciveMoneyService;
        private readonly IDapperGenericRepository<ReceivceOrPayMoney> _payOrReciveMoneyRepository;
        public ReciveMoneyController(IPayOrReciveMoneyService payOrReciveMoneyService, IDapperGenericRepository<ReceivceOrPayMoney> payOrReciveMoneyRepository)
        {
            _payOrReciveMoneyService = payOrReciveMoneyService;
            _payOrReciveMoneyRepository = payOrReciveMoneyRepository;
        }

        #endregion

        #region [HTTP Get Index Method]

        public async Task<IActionResult> Index()
        {
            return StatusCode(200, await _payOrReciveMoneyService.GetAllRecivesForToday());
        }

        #endregion

        #region [HTTP Post Create Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            return StatusCode(200, await _payOrReciveMoneyService.CreateReciveMoney(payOrReciveMoneyDto));
        }

        #endregion

        #region [HTTP Get Edit Method]

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(string id)
        {
            return StatusCode(200, await _payOrReciveMoneyRepository.GetEntityByIdAsync<ReceivceOrPayMoney>("ReciveOrPayMoneyStoreProcedure", id));
        }

        #endregion

        #region [HTTP Post Edit Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            return StatusCode(200, await _payOrReciveMoneyService.EditReciveMoney(payOrReciveMoneyDto));
        }

        #endregion

        #region [HTTP Post Delete Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(PayOrReciveMoneyDto payOrReciveMoneyDto)
        {
            return StatusCode(200, await _payOrReciveMoneyService.DeleteReciveMoney(payOrReciveMoneyDto));
        }

        #endregion
    }
}
