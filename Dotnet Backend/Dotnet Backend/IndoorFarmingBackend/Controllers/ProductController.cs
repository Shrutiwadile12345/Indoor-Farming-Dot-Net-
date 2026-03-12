using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IUserService _userService;

        public ProductController(IProductService productService, IUserService userService)
        {
            _productService = productService;
            _userService = userService;
        }

        [HttpPost("vendor")]
        public async Task<ActionResult<ProductResponseDto>> Create([FromBody] ProductRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _productService.CreateAsync(dto, user);
            return Ok(result);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll()
        {
            var result = await _productService.GetAllProductsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetById(long id)
        {
            var result = await _productService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPut("vendor/{id}")]
        public async Task<ActionResult<ProductResponseDto>> Update(long id, [FromBody] ProductRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _productService.UpdateAsync(id, dto, user);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var user = await GetCurrentUserAsync();
            await _productService.DeleteAsync(id, user);
            return Ok();
        }

        [HttpGet("vendor")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetVendorProducts()
        {
            var user = await GetCurrentUserAsync();
            var result = await _productService.GetVendorProductsAsync(user.Id);
            return Ok(result);
        }

        private async Task<User> GetCurrentUserAsync()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (email == null) throw new UnauthorizedAccessException();
            var userDto = await _userService.GetByEmailAsync(email);
            // This is a bit inefficient, but for mirroring Spring and simplicity:
            return new User { Id = userDto.Id, Email = userDto.Email, Role = Enum.Parse<Role>(userDto.Role), Name = userDto.Name };
        }
    }
}
