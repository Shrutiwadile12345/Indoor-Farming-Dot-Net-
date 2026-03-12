using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;

        public OrderController(IOrderService orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponseDto>> PlaceOrder([FromBody] OrderRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _orderService.PlaceOrderAsync(dto, user);
            return Ok(result);
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<OrderResponseDto>> Checkout()
        {
            var user = await GetCurrentUserAsync();
            var result = await _orderService.CheckoutFromCartAsync(user);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetMyOrders()
        {
            var user = await GetCurrentUserAsync();
            var result = await _orderService.GetUserOrdersAsync(user);
            return Ok(result);
        }

        [HttpPost("{id}/confirm")]
        public async Task<IActionResult> ConfirmOrder(long id)
        {
            await _orderService.ConfirmOrderAsync(id);
            return Ok();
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
