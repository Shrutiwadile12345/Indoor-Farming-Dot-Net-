using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("stats")]
        [AllowAnonymous]
        public async Task<ActionResult<DashboardStatsDto>> GetStats()
        {
            var result = await _dashboardService.GetStatsAsync();
            return Ok(result);
        }

        [HttpGet("sales")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<SalesDataDto>>> GetSales()
        {
            var result = await _dashboardService.GetSalesDataAsync();
            return Ok(result);
        }
    }
}
