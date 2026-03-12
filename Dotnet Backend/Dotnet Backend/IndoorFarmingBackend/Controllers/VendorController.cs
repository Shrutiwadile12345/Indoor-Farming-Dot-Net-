using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/vendor")]
    [Authorize]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;
        private readonly IUserService _userService;

        public VendorController(IVendorService vendorService, IUserService userService)
        {
            _vendorService = vendorService;
            _userService = userService;
        }

        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] VendorApplyRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            await _vendorService.ApplyForVendorAsync(dto, user);
            return Ok(new { message = "Application submitted successfully" });
        }

        private async Task<User> GetCurrentUserAsync()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (email == null) throw new UnauthorizedAccessException();
            var userDto = await _userService.GetByEmailAsync(email);
            return new User { Id = userDto.Id, Email = userDto.Email, Role = Enum.Parse<Role>(userDto.Role), Name = userDto.Name };
        }
    }
}
