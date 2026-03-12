using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/cart")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IUserService _userService;

        public CartController(ICartService cartService, IUserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        [HttpPost("add")]
        public async Task<ActionResult<CartResponseDto>> AddToCart([FromBody] AddToCartDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _cartService.AddToCartAsync(dto, user);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<CartResponseDto>> GetCart()
        {
            var user = await GetCurrentUserAsync();
            var result = await _cartService.GetCartAsync(user);
            return Ok(result);
        }

        [HttpPut("item/{itemId}")]
        public async Task<ActionResult<CartResponseDto>> UpdateQuantity(long itemId, [FromQuery] int quantity)
        {
            var user = await GetCurrentUserAsync();
            var result = await _cartService.UpdateCartItemQuantityAsync(itemId, quantity, user);
            return Ok(result);
        }

        [HttpDelete("item/{itemId}")]
        public async Task<IActionResult> RemoveItem(long itemId)
        {
            var user = await GetCurrentUserAsync();
            await _cartService.RemoveCartItemAsync(itemId, user);
            return Ok();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var user = await GetCurrentUserAsync();
            await _cartService.ClearCartAsync(user);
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
