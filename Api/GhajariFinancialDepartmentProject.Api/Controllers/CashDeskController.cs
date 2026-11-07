using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.AdadAvalService;
using GhajariFinancialDepartmentProject.Application.Contracts.Persistence.CashDeskService;
using GhajariFinancialDepartmentProject.Domain.Entitites.GhajariFinancialDepartmentEntities;
using Microsoft.AspNetCore.Mvc;

namespace GhajariFinancialDepartmentProject.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CashDeskController : Controller
    {
        private readonly IChashDeskService _chashDeskService;
        private readonly IAdadAvalService _adadAvalService;

        public CashDeskController(IChashDeskService chashDeskService, IAdadAvalService adadAvalService)
        {
            _chashDeskService = chashDeskService;
            _adadAvalService = adadAvalService;
        }

        public async Task<IActionResult> Index()
        {
            AdadAval findTodayAdadAval = await _adadAvalService.GetAdadAvalForToday();

            if (findTodayAdadAval is null)
            {
                return RedirectToAction("GetTodayAdadAval", "AdadAval");
            }

            return StatusCode(200, await _chashDeskService.CalculateTodayCashDesk(DateTime.Now.Date));
        }
    }
}
