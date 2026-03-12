namespace IndoorFarmingBackend.Dtos
{
    public record MarketplaceCropRequestDto(
        string CropName,
        string? Description,
        double PricePerKg,
        double AvailableQuantityKg,
        string? Quality,
        string? HarvestDate
    );

    public record MarketplaceCropResponseDto(
        long Id,
        string CropName,
        string? Description,
        double PricePerKg,
        double AvailableQuantityKg,
        string? Quality,
        string? FarmerName,
        string? HarvestDate,
        DateTime ListedAt
    );

    public record OrderItemRequestDto(
        string ItemType,
        long? ProductId,
        long? MarketplaceCropId,
        int Quantity
    );

    public record OrderRequestDto(
        List<OrderItemRequestDto> Items
    );

    public record OrderItemResponseDto(
        string ItemName,
        string ItemType,
        int Quantity,
        double Price
    );

    public record OrderResponseDto(
        long OrderId,
        double TotalAmount,
        string Status,
        DateTime OrderDate,
        List<OrderItemResponseDto> Items
    );

    public record AddToCartDto(
        string ItemType,
        long? ProductId,
        long? MarketplaceCropId,
        int Quantity
    );

    public record CartItemResponseDto(
        long CartItemId,
        string ItemName,
        string ItemType,
        int Quantity,
        double PricePerUnit,
        double TotalPrice
    );

    public record CartResponseDto(
        long CartId,
        List<CartItemResponseDto> Items,
        double TotalAmount,
        int TotalItems
    );
}
