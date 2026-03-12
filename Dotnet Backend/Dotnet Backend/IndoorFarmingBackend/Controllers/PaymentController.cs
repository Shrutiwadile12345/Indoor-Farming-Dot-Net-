using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/payment")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IUserService _userService; // Injected IUserService

        public PaymentController(IPaymentService paymentService, IUserService userService) // Modified constructor
        {
            _paymentService = paymentService;
            _userService = userService; // Assigned IUserService
        }

        [HttpPost("create-order")]
        public async Task<ActionResult<RazorpayOrderResponseDto>> CreateOrder([FromBody] CreateOrderRequestDto dto)
        {
            try
            {
                var result = await _paymentService.CreateOrderAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating Razorpay order: {ex.Message}");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("verify")]
        public IActionResult VerifyPayment([FromBody] PaymentVerificationDto dto)
        {
            var isValid = _paymentService.VerifyPayment(dto);
            if (isValid)
            {
                return Ok(new { status = "success", message = "Payment verified successfully" });
            }
            return BadRequest(new { status = "failure", message = "Invalid payment signature" });
        }

        [HttpPost("verify-subscription")]
        public async Task<ActionResult<SubscriptionVerificationResponseDto>> VerifySubscription([FromQuery] string razorpayOrderId, [FromQuery] string razorpayPaymentId, [FromQuery] string razorpaySignature, [FromQuery] long planId)
        {
            var dto = new PaymentVerificationDto(razorpayOrderId, razorpayPaymentId, razorpaySignature);
            var user = await GetCurrentUserAsync();
            var result = await _paymentService.VerifySubscriptionAsync(dto, planId, user);
            
            if (result.Success) return Ok(result);
            return BadRequest(result);
        }

        private async Task<User> GetCurrentUserAsync()
        {
            var email = User.FindFirstValue(System.Security.Claims.ClaimTypes.Email);
            if (email == null) throw new UnauthorizedAccessException();
            var userDto = await _userService.GetByEmailAsync(email);
            return new User { Id = userDto.Id, Email = userDto.Email, Role = Enum.Parse<Role>(userDto.Role), Name = userDto.Name };
        }
    }
}
