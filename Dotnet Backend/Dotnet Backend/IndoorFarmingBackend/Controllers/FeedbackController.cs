using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/feedback")]
    [Authorize]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IUserService _userService;

        public FeedbackController(IFeedbackService feedbackService, IUserService userService)
        {
            _feedbackService = feedbackService;
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult<FeedbackResponseDto>> Create([FromBody] FeedbackRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _feedbackService.CreateFeedbackAsync(user.Id, dto);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FeedbackResponseDto>>> GetAll()
        {
            // Optionally restrict to Admin
            var result = await _feedbackService.GetAllFeedbackAsync();
            return Ok(result);
        }

        [HttpGet("all")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<IEnumerable<FeedbackResponseDto>>> GetAllForAdmin()
        {
            var result = await _feedbackService.GetAllFeedbackAsync();
            return Ok(result);
        }

        [HttpGet("positive")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<FeedbackResponseDto>>> GetPositive()
        {
            var result = await _feedbackService.GetPositiveFeedbackAsync();
            return Ok(result);
        }

        private async Task<User> GetCurrentUserAsync()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) throw new UnauthorizedAccessException();
            
            var userDto = await _userService.GetByEmailAsync(email);
            return new User 
            { 
                Id = userDto.Id, 
                Email = userDto.Email, 
                Role = Enum.Parse<Role>(userDto.Role), 
                Name = userDto.Name 
            };
        }
    }
}
