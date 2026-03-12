using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> PlaceOrderAsync(OrderRequestDto dto, User user);
        Task<OrderResponseDto> CheckoutFromCartAsync(User user);
        Task ConfirmOrderAsync(long orderId);
        Task<IEnumerable<OrderResponseDto>> GetUserOrdersAsync(User user);
    }

    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMarketplaceCropRepository _cropRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, IMarketplaceCropRepository cropRepository, ICartRepository cartRepository, ICartItemRepository cartItemRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _cropRepository = cropRepository;
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
        }

        public async Task<OrderResponseDto> PlaceOrderAsync(OrderRequestDto dto, User user)
        {
            var order = new Order
            {
                BuyerId = user.Id,
                OrderStatus = OrderStatus.PENDING_PAYMENT,
                OrderDate = DateTime.UtcNow,
                IsPaid = false,
                Items = new List<OrderItem>()
            };

            double totalAmount = 0;
            bool hasProducts = false;
            bool hasCrops = false;

            foreach (var itemDto in dto.Items)
            {
                var item = new OrderItem { Quantity = itemDto.Quantity };
                if (itemDto.ItemType.ToUpper() == "PRODUCT" && itemDto.ProductId.HasValue)
                {
                    var product = await _productRepository.GetByIdAsync(itemDto.ProductId.Value);
                    if (product == null || product.StockQuantity < itemDto.Quantity) throw new Exception("Invalid product or stock");
                    item.ProductId = product.Id;
                    item.PricePerUnit = product.Price;
                    hasProducts = true;
                }
                else if (itemDto.ItemType.ToUpper() == "CROP" && itemDto.MarketplaceCropId.HasValue)
                {
                    var crop = await _cropRepository.GetByIdAsync(itemDto.MarketplaceCropId.Value);
                    if (crop == null || crop.Status != ListingStatus.ACTIVE || crop.AvailableQuantityKg < itemDto.Quantity) throw new Exception("Invalid crop or quantity");
                    item.MarketplaceCropId = crop.Id;
                    item.PricePerUnit = crop.PricePerKg;
                    hasCrops = true;
                }
                item.TotalPrice = item.PricePerUnit * item.Quantity;
                totalAmount += item.TotalPrice;
                order.Items.Add(item);
            }

            order.TotalAmount = totalAmount;
            order.OrderType = (hasProducts && hasCrops) ? OrderType.MIXED : hasProducts ? OrderType.VENDOR_PRODUCT : OrderType.FARMER_CROP;

            await _orderRepository.AddAsync(order);
            return MapToResponse(order);
        }

        public async Task<OrderResponseDto> CheckoutFromCartAsync(User user)
        {
            var cart = await _cartRepository.GetByUserIdAsync(user.Id);
            if (cart == null || !cart.Items.Any()) throw new Exception("Cart is empty");

            var order = new Order
            {
                BuyerId = user.Id,
                OrderStatus = OrderStatus.PENDING_PAYMENT,
                OrderDate = DateTime.UtcNow,
                IsPaid = false,
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    MarketplaceCropId = i.MarketplaceCropId,
                    Quantity = i.Quantity,
                    PricePerUnit = i.PricePerUnit,
                    TotalPrice = i.PricePerUnit * i.Quantity
                }).ToList()
            };

            order.TotalAmount = order.Items.Sum(i => i.TotalPrice);
            bool hasProducts = order.Items.Any(i => i.ProductId.HasValue);
            bool hasCrops = order.Items.Any(i => i.MarketplaceCropId.HasValue);
            order.OrderType = (hasProducts && hasCrops) ? OrderType.MIXED : hasProducts ? OrderType.VENDOR_PRODUCT : OrderType.FARMER_CROP;

            await _orderRepository.AddAsync(order);
            return MapToResponse(order);
        }

        public async Task ConfirmOrderAsync(long orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.IsPaid) return;

            foreach (var item in order.Items)
            {
                if (item.ProductId.HasValue)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId.Value);
                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;
                        await _productRepository.UpdateAsync(product);
                    }
                }
                else if (item.MarketplaceCropId.HasValue)
                {
                    var crop = await _cropRepository.GetByIdAsync(item.MarketplaceCropId.Value);
                    if (crop != null)
                    {
                        crop.AvailableQuantityKg -= item.Quantity;
                        await _cropRepository.UpdateAsync(crop);
                    }
                }
            }

            order.IsPaid = true;
            order.OrderStatus = OrderStatus.PAID;
            await _orderRepository.UpdateAsync(order);

            // Clear the user's cart after successful payment
            var cart = await _cartRepository.GetByUserIdAsync(order.BuyerId);
            if (cart != null && cart.Items.Any())
            {
                await _cartItemRepository.DeleteRangeAsync(cart.Items);
            }
        }

        public async Task<IEnumerable<OrderResponseDto>> GetUserOrdersAsync(User user)
        {
            var orders = await _orderRepository.GetByBuyerIdAsync(user.Id);
            return orders.Select(MapToResponse);
        }

        private OrderResponseDto MapToResponse(Order order)
        {
            return new OrderResponseDto(
                order.Id,
                order.TotalAmount,
                order.OrderStatus.ToString(),
                order.OrderDate,
                order.Items.Select(i => new OrderItemResponseDto(
                    i.Product?.Name ?? i.MarketplaceCrop?.CropName ?? "Unknown",
                    i.ProductId.HasValue ? "PRODUCT" : "CROP",
                    i.Quantity,
                    i.PricePerUnit
                )).ToList()
            );
        }
    }
}
