using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "ADMIN")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("stats")]
        public async Task<ActionResult<AdminStatsDto>> GetStats()
        {
            try
            {
                var stats = await _adminService.GetAdminStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message, details = ex.InnerException?.Message });
            }
        }

        [HttpGet("vendor-requests")]
        public async Task<ActionResult<IEnumerable<VendorRequestResponseDto>>> GetVendorRequests()
        {
            try
            {
                var requests = await _adminService.GetPendingVendorRequestsAsync();
                return Ok(requests);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message, details = ex.InnerException?.Message });
            }
        }

        [HttpPost("vendor-requests/{id}/approve")]
        public async Task<IActionResult> ApproveRequest(long id)
        {
            await _adminService.ApproveVendorRequestAsync(id);
            return Ok(new { message = "Vendor request approved" });
        }

        [HttpPost("vendor-requests/{id}/reject")]
        public async Task<IActionResult> RejectRequest(long id)
        {
            await _adminService.RejectVendorRequestAsync(id);
            return Ok(new { message = "Vendor request rejected" });
        }

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            try
            {
                var users = await _adminService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message, details = ex.InnerException?.Message });
            }
        }
    }
}
