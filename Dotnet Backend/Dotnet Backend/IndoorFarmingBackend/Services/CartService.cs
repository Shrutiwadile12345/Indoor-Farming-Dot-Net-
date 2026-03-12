using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface ICartService
    {
        Task<CartResponseDto> AddToCartAsync(AddToCartDto dto, User user);
        Task<CartResponseDto> GetCartAsync(User user);
        Task<CartResponseDto> UpdateCartItemQuantityAsync(long cartItemId, int quantity, User user);
        Task RemoveCartItemAsync(long cartItemId, User user);
        Task ClearCartAsync(User user);
    }

    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMarketplaceCropRepository _cropRepository;

        public CartService(ICartRepository cartRepository, ICartItemRepository cartItemRepository, IProductRepository productRepository, IMarketplaceCropRepository cropRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
            _cropRepository = cropRepository;
        }

        public async Task<CartResponseDto> AddToCartAsync(AddToCartDto dto, User user)
        {
            var cart = await _cartRepository.GetByUserIdAsync(user.Id);
            if (cart == null)
            {
                cart = new Cart { UserId = user.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
                await _cartRepository.AddAsync(cart);
            }

            var cartItem = new CartItem { CartId = cart.Id, Quantity = dto.Quantity };

            if (dto.ItemType.ToUpper() == "PRODUCT" && dto.ProductId.HasValue)
            {
                var product = await _productRepository.GetByIdAsync(dto.ProductId.Value);
                if (product == null) throw new Exception("Product not found");
                if (product.StockQuantity < dto.Quantity) throw new Exception("Insufficient stock");

                cartItem.ProductId = product.Id;
                cartItem.ItemType = ItemType.PRODUCT;
                cartItem.PricePerUnit = product.Price;
            }
            else if (dto.ItemType.ToUpper() == "CROP" && dto.MarketplaceCropId.HasValue)
            {
                var crop = await _cropRepository.GetByIdAsync(dto.MarketplaceCropId.Value);
                if (crop == null) throw new Exception("Crop not found");
                if (crop.Status != ListingStatus.ACTIVE) throw new Exception("Crop is not available");
                if (crop.AvailableQuantityKg < dto.Quantity) throw new Exception("Insufficient quantity");

                cartItem.MarketplaceCropId = crop.Id;
                cartItem.ItemType = ItemType.CROP;
                cartItem.PricePerUnit = crop.PricePerKg;
            }
            else
            {
                throw new Exception("Invalid item type or missing ID");
            }

            await _cartItemRepository.AddAsync(cartItem);
            return await GetCartAsync(user);
        }

        public async Task<CartResponseDto> GetCartAsync(User user)
        {
            var cart = await _cartRepository.GetByUserIdAsync(user.Id);
            if (cart == null)
            {
                cart = new Cart { UserId = user.Id, IsActive = true, CreatedAt = DateTime.UtcNow };
                await _cartRepository.AddAsync(cart);
            }

            var itemDtos = cart.Items.Select(item => new CartItemResponseDto(
                item.Id,
                item.ItemType == ItemType.PRODUCT ? item.Product?.Name ?? "Unknown" : item.MarketplaceCrop?.CropName ?? "Unknown",
                item.ItemType.ToString(),
                item.Quantity,
                item.PricePerUnit,
                item.PricePerUnit * item.Quantity
            )).ToList();

            return new CartResponseDto(
                cart.Id,
                itemDtos,
                itemDtos.Sum(i => i.TotalPrice),
                itemDtos.Sum(i => i.Quantity)
            );
        }

        public async Task<CartResponseDto> UpdateCartItemQuantityAsync(long cartItemId, int quantity, User user)
        {
            var item = await _cartItemRepository.GetByIdAsync(cartItemId);
            if (item == null || item.Cart?.UserId != user.Id) throw new Exception("Unauthorized or item not found");
            if (quantity <= 0) throw new Exception("Quantity must be positive");

            item.Quantity = quantity;
            await _cartItemRepository.UpdateAsync(item);
            return await GetCartAsync(user);
        }

        public async Task RemoveCartItemAsync(long cartItemId, User user)
        {
            var item = await _cartItemRepository.GetByIdAsync(cartItemId);
            if (item == null || item.Cart?.UserId != user.Id) throw new Exception("Unauthorized or item not found");
            await _cartItemRepository.DeleteAsync(cartItemId);
        }

        public async Task ClearCartAsync(User user)
        {
            var cart = await _cartRepository.GetByUserIdAsync(user.Id);
            if (cart != null)
            {
                await _cartItemRepository.DeleteRangeAsync(cart.Items);
            }
        }
    }
}
