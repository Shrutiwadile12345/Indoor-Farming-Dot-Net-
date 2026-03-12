namespace IndoorFarmingBackend.Dtos
{
    public record LoginRequestDto(string Email, string Password);

    public record UserResponseDto(
        long Id,
        string Name,
        string Email,
        string Role,
        string? MobileNumber,
        bool Verified,
        DateTime CreatedAt
    );

    public record AuthResponseDto(
        string Token,
        UserResponseDto User
    );
}
