namespace IndoorFarmingBackend.Dtos
{
    public record EnvironmentRecordRequestDto(
        string? CropType,
        double Temperature,
        double Humidity,
        double Moisture,
        double LightIntensity,
        string? AiSuggestion
    );

    public record EnvironmentRecordResponseDto(
        long Id,
        double Temperature,
        double Humidity,
        double Moisture,
        double LightIntensity,
        string? AiSuggestion,
        string? CropType,
        DateTime RecordedAt
    );
}
