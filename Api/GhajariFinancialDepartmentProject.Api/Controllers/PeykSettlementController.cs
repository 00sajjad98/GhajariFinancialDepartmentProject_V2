using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykServices;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.PeykSettlementService;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykCreditorOrDebtor;
using GhajariFinancialDepartmentProject.Domain.DTOs.PeykSettlement;
using Microsoft.AspNetCore.Mvc;

namespace GhajariFinancialDepartmentProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeykSettlementController : ControllerBase
    {
        private readonly IPeykService _peykService;
        private readonly IPeykSettlementService _peykSettlementService;

        public PeykSettlementController(IPeykService peykService, IPeykSettlementService peykSettlementService)
        {
            _peykService = peykService;
            _peykSettlementService = peykSettlementService;
        }

        #region [HTTP Get Show Today Peyks]

        [HttpGet]
        public async Task<IActionResult> ShoowTodayPeyks()
        {
            return StatusCode(200, await _peykService.ShowTodayPeyks());
        }

        #endregion
        #region [HTTP Get New Peyk]

        [HttpGet]
        public async Task<IActionResult> FindNewPeyk()
        {
            await _peykService.InsertPeykFromPiaz();
            return RedirectToAction(nameof(ShoowTodayPeyks));
        }

        #endregion

        #region [HTTP Get Peyk Settlement]

        [HttpGet("{peykId}")]
        public async Task<IActionResult> PeykSettlement(string peykId)
        {
            return StatusCode(200, await _peykSettlementService.ShowPeykSettlementForThisPeyk(peykId, DateTime.Now));
        }

        #endregion
        #region [HTTP POST Peyk Settlement]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FinalPeykSettlementDto finalPeykSettlementDto)
        {
            return StatusCode(200, await _peykSettlementService.InsertFinalPeykSettlementToDbAsnyc(finalPeykSettlementDto, DateTime.Now));
        }

        #endregion

        #region [HTTP Get Update Peyk Settlement]

        [HttpGet("Edit/{peykId}")]
        public async Task<IActionResult> Edit(string peykId)
        {
            return StatusCode(200, await _peykSettlementService.ShowPeykSettlementForThisPeyk(peykId, DateTime.Now));
        }

        #endregion
        #region [HTTP Post Update Peyk Settlement]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FinalPeykSettlementDto finalPeykSettlementDto)
        {
            return
                StatusCode(200, await _peykSettlementService.UpdateFinalPeykSettlementToDbAsnyc(finalPeykSettlementDto, DateTime.Now));
        }
        #endregion

        #region Peyk Creditor Or Debtor

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PeykCreditorOrDebtor(PeykCreditorOrDebtorDTO dto)
        {
            await _peykService.CreatePeykCreditorOrDebtor(dto);
            return StatusCode(200, dto);
        }

        #endregion
    }
}
