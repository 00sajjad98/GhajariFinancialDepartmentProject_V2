using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.KadriServices;
using GhajariFinancialDepartmentProject.Domain.DTOs.Kadri;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.AspNetCore.Mvc;

namespace GhajariFinancialDepartmentProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KadriController : ControllerBase
    {
        #region Constructor
        private readonly IKadriService _kadriService;

        public KadriController(IKadriService kadriService)
        {
            _kadriService = kadriService;
        }
        #endregion

        #region [HTTP Get Index Method]

        [HttpGet]
        public async Task<IActionResult> Index() => StatusCode(200, await _kadriService.GetAllKadrisForThisDate(DateTime.Now.Date));

        #endregion

        #region {HTTP POST Create Method}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KadriDTO kadriDto) => StatusCode(200, await _kadriService.CreateKadri(kadriDto));

        #endregion

        #region [HTTP Get Update Method]

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(string id) => StatusCode(200, await _kadriService.GetKadriById(id));

        #endregion

        #region [HTTP Post Update Method]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(KadriDTO kadriDto) => StatusCode(200, await _kadriService.UpdateKadri(kadriDto));

        #endregion

        #region [HTTP Post Delete method ]

        [HttpGet]
        public async Task<IActionResult> Delete(KadriDTO kadriDto) => StatusCode(200, await _kadriService.DeleteKadriById(kadriDto));

        #endregion
    }
}
