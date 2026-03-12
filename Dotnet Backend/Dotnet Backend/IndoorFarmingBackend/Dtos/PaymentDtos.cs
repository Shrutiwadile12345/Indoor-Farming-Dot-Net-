namespace IndoorFarmingBackend.Dtos
{
    public class CreateOrderRequestDto
    {
        public long Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public string Receipt { get; set; } = string.Empty;
    }

    public record RazorpayOrderResponseDto(
        string RazorpayOrderId,
        long Amount,
        string Currency,
        string Status,
        string KeyId
    );

    public record PaymentVerificationDto(
        string RazorpayOrderId,
        string RazorpayPaymentId,
        string RazorpaySignature
    );

    public record SubscriptionVerificationResponseDto(
        bool Success,
        string Message,
        string? Token,
        UserResponseDto? User
    );
}
