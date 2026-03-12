namespace IndoorFarmingBackend.Dtos
{
    public record RegisterRequestDto(
        string Name,
        string Email,
        string Password,
        string? MobileNumber,
        string? Role
    );

    public record ProductRequestDto(
        string Name,
        string? Description,
        double Price,
        int StockQuantity,
        string Category
    );

    public record ProductResponseDto(
        long ProductId,
        string Name,
        string? Description,
        double Price,
        int StockQuantity,
        string Category,
        string VendorName
    );
}
