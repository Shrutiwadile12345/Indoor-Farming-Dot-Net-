using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateAsync(ProductRequestDto dto, User vendor);
        Task<ProductResponseDto> UpdateAsync(long productId, ProductRequestDto dto, User vendor);
        Task DeleteAsync(long productId, User currentUser);
        Task<IEnumerable<ProductResponseDto>> GetVendorProductsAsync(long vendorId);
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();
        Task<ProductResponseDto> GetByIdAsync(long productId);
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductResponseDto> CreateAsync(ProductRequestDto dto, User vendor)
        {
            if (vendor.Role != Role.VENDOR && vendor.Role != Role.SUBSCRIBED_VENDOR)
            {
                throw new Exception("Only vendors can create products");
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                Category = Enum.Parse<ProductCategory>(dto.Category.ToUpper()),
                VendorId = vendor.Id
            };

            await _productRepository.AddAsync(product);
            product.Vendor = vendor; // Ensure vendor is attached for mapping

            return MapToResponse(product);
        }

        public async Task<ProductResponseDto> UpdateAsync(long productId, ProductRequestDto dto, User vendor)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null || product.VendorId != vendor.Id)
            {
                throw new Exception("Unauthorized or product not found");
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.Category = Enum.Parse<ProductCategory>(dto.Category.ToUpper());

            await _productRepository.UpdateAsync(product);
            return MapToResponse(product);
        }

        public async Task DeleteAsync(long productId, User currentUser)
        {
            if (currentUser.Role == Role.ADMIN)
            {
                await _productRepository.DeleteAsync(productId);
                return;
            }

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null || product.VendorId != currentUser.Id)
            {
                throw new Exception("Unauthorized delete");
            }

            await _productRepository.DeleteAsync(productId);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetVendorProductsAsync(long vendorId)
        {
            var products = await _productRepository.GetByVendorIdAsync(vendorId);
            return products.Select(MapToResponse);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(MapToResponse);
        }

        public async Task<ProductResponseDto> GetByIdAsync(long productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) throw new Exception("Product not found");
            return MapToResponse(product);
        }

        private ProductResponseDto MapToResponse(Product product)
        {
            return new ProductResponseDto(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.StockQuantity,
                product.Category.ToString(),
                product.Vendor?.Name ?? "Unknown"
            );
        }
    }
}
