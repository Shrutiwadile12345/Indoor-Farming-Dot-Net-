using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/environment")]
    [Authorize]
    public class EnvironmentController : ControllerBase
    {
        private readonly IEnvironmentService _environmentService;
        private readonly IUserService _userService;

        public EnvironmentController(IEnvironmentService environmentService, IUserService userService)
        {
            _environmentService = environmentService;
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult<EnvironmentRecordResponseDto>> CreateRecord([FromBody] EnvironmentRecordRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _environmentService.SaveAsync(dto, user);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnvironmentRecordResponseDto>>> GetMyRecords()
        {
            var user = await GetCurrentUserAsync();
            var result = await _environmentService.GetUserRecordsAsync(user);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecord(long id)
        {
            var user = await GetCurrentUserAsync();
            await _environmentService.DeleteRecordAsync(id, user);
            return Ok(new { message = "Record deleted successfully" });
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
