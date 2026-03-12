using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/marketplace")]
    [Authorize]
    public class MarketplaceController : ControllerBase
    {
        private readonly IMarketplaceService _marketplaceService;
        private readonly IUserService _userService;

        public MarketplaceController(IMarketplaceService marketplaceService, IUserService userService)
        {
            _marketplaceService = marketplaceService;
            _userService = userService;
        }

        [HttpPost("farmer/list-crop")]
        public async Task<ActionResult<MarketplaceCropResponseDto>> ListCrop([FromBody] MarketplaceCropRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _marketplaceService.ListCropForSaleAsync(dto, user);
            return Ok(result);
        }

        [HttpPut("farmer/crop/{id}")]
        public async Task<ActionResult<MarketplaceCropResponseDto>> UpdateCrop(long id, [FromBody] MarketplaceCropRequestDto dto)
        {
            var user = await GetCurrentUserAsync();
            var result = await _marketplaceService.UpdateCropListingAsync(id, dto, user);
            return Ok(result);
        }

        [HttpDelete("farmer/crop/{id}")]
        public async Task<IActionResult> DeleteCrop(long id)
        {
            var user = await GetCurrentUserAsync();
            await _marketplaceService.RemoveCropListingAsync(id, user);
            return Ok(new { message = "Listing removed successfully" });
        }

        [HttpGet("crops")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<MarketplaceCropResponseDto>>> GetAllCrops()
        {
            var result = await _marketplaceService.GetAllAvailableCropsAsync();
            return Ok(result);
        }

        [HttpGet("products")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAllProducts()
        {
            var result = await _marketplaceService.GetAllVendorProductsAsync();
            return Ok(result);
        }

        [HttpGet("farmer/my-listings")]
        public async Task<ActionResult<IEnumerable<MarketplaceCropResponseDto>>> GetFarmerCrops()
        {
            var user = await GetCurrentUserAsync();
            var result = await _marketplaceService.GetFarmerListingsAsync(user);
            return Ok(result);
        }

        [HttpGet("admin/all-crops")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<IEnumerable<MarketplaceCropResponseDto>>> GetAllAdminCrops()
        {
            var result = await _marketplaceService.GetAllCropsForAdminAsync();
            return Ok(result);
        }

        [HttpDelete("admin/crop/{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> AdminDeleteCrop(long id)
        {
            // Admin can delete any listing, but logic in service currently checks farmer id.
            // Let's create a more flexible admin delete in service if needed, 
            // but for now, we'll bypass the farmer check by creating a dummy user if service requires it, 
            // OR just call repository directly if authorized.
            // Better to fix Service to allow Admin delete.
            
            // For now, let's assume admin delete still needs some logic.
            // Actually, I'll update MarketplaceService.RemoveCropListingAsync to handle ADMIN role.
            
            var user = await GetCurrentUserAsync();
            await _marketplaceService.RemoveCropListingAsync(id, user);
            return Ok(new { message = "Listing removal enforced by Admin" });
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
