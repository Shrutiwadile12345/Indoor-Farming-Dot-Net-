using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface IMarketplaceService
    {
        Task<MarketplaceCropResponseDto> ListCropForSaleAsync(MarketplaceCropRequestDto dto, User farmer);
        Task<MarketplaceCropResponseDto> UpdateCropListingAsync(long cropId, MarketplaceCropRequestDto dto, User farmer);
        Task RemoveCropListingAsync(long cropId, User farmer);
        Task<IEnumerable<MarketplaceCropResponseDto>> GetFarmerListingsAsync(User farmer);
        Task<IEnumerable<MarketplaceCropResponseDto>> GetAllAvailableCropsAsync();
        Task<IEnumerable<MarketplaceCropResponseDto>> GetAllCropsForAdminAsync();
        Task<IEnumerable<ProductResponseDto>> GetAllVendorProductsAsync();
        // Add search methods as needed
    }

    public class MarketplaceService : IMarketplaceService
    {
        private readonly IMarketplaceCropRepository _cropRepository;
        private readonly IProductRepository _productRepository;

        public MarketplaceService(IMarketplaceCropRepository cropRepository, IProductRepository productRepository)
        {
            _cropRepository = cropRepository;
            _productRepository = productRepository;
        }

        public async Task<MarketplaceCropResponseDto> ListCropForSaleAsync(MarketplaceCropRequestDto dto, User farmer)
        {
            if (farmer.Role != Role.SUBSCRIBED_USER && farmer.Role != Role.SUBSCRIBED_VENDOR)
            {
                throw new Exception("Only farmers and subscribed users can list crops for sale");
            }

            var crop = new MarketplaceCrop
            {
                FarmerId = farmer.Id,
                CropName = dto.CropName,
                Description = dto.Description,
                PricePerKg = dto.PricePerKg,
                AvailableQuantityKg = dto.AvailableQuantityKg,
                Quality = dto.Quality,
                HarvestDate = dto.HarvestDate,
                Status = ListingStatus.ACTIVE,
                ListedAt = DateTime.UtcNow
            };

            await _cropRepository.AddAsync(crop);
            crop.Farmer = farmer;

            return MapToResponse(crop);
        }

        public async Task<MarketplaceCropResponseDto> UpdateCropListingAsync(long cropId, MarketplaceCropRequestDto dto, User farmer)
        {
            var crop = await _cropRepository.GetByIdAsync(cropId);
            if (crop == null || (crop.FarmerId != farmer.Id && farmer.Role != Role.ADMIN))
            {
                throw new Exception("Crop listing not found or unauthorized");
            }

            crop.CropName = dto.CropName;
            crop.Description = dto.Description;
            crop.PricePerKg = dto.PricePerKg;
            crop.AvailableQuantityKg = dto.AvailableQuantityKg;
            crop.Quality = dto.Quality;

            await _cropRepository.UpdateAsync(crop);
            return MapToResponse(crop);
        }

        public async Task RemoveCropListingAsync(long cropId, User farmer)
        {
            var crop = await _cropRepository.GetByIdAsync(cropId);
            if (crop == null || (crop.FarmerId != farmer.Id && farmer.Role != Role.ADMIN))
            {
                throw new Exception("Unauthorized");
            }

            await _cropRepository.DeleteAsync(cropId);
        }

        public async Task<IEnumerable<MarketplaceCropResponseDto>> GetFarmerListingsAsync(User farmer)
        {
            var crops = await _cropRepository.GetByFarmerIdAsync(farmer.Id);
            return crops.Where(c => c.Status == ListingStatus.ACTIVE).Select(MapToResponse);
        }

        public async Task<IEnumerable<MarketplaceCropResponseDto>> GetAllAvailableCropsAsync()
        {
            var crops = await _cropRepository.GetAllActiveAsync();
            return crops.Select(MapToResponse);
        }

        public async Task<IEnumerable<MarketplaceCropResponseDto>> GetAllCropsForAdminAsync()
        {
            var crops = await _cropRepository.GetAllAsync();
            return crops.Select(MapToResponse);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllVendorProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(p => new ProductResponseDto(
                p.Id, p.Name, p.Description, p.Price, p.StockQuantity, p.Category.ToString(), p.Vendor?.Name ?? "Unknown"
            ));
        }

        private MarketplaceCropResponseDto MapToResponse(MarketplaceCrop crop)
        {
            return new MarketplaceCropResponseDto(
                crop.Id,
                crop.CropName,
                crop.Description,
                crop.PricePerKg,
                crop.AvailableQuantityKg,
                crop.Quality,
                crop.Farmer?.Name,
                crop.HarvestDate,
                crop.ListedAt
            );
        }
    }
}
