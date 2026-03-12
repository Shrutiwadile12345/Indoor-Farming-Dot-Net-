namespace IndoorFarmingBackend.Dtos
{
    public record FeedbackRequestDto(
        string Message,
        int Rating
    );

    public record FeedbackResponseDto(
        long Id,
        string UserName,
        string Message,
        int Rating,
        DateTime CreatedAt
    );
}
