using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface IEnvironmentService
    {
        Task<EnvironmentRecordResponseDto> SaveAsync(EnvironmentRecordRequestDto dto, User user);
        Task<IEnumerable<EnvironmentRecordResponseDto>> GetUserRecordsAsync(User user);
        Task DeleteRecordAsync(long id, User user);
    }

    public class EnvironmentService : IEnvironmentService
    {
        private readonly IEnvironmentRecordRepository _repository;
        private readonly ISubscriptionCheckService _subscriptionCheck;

        public EnvironmentService(IEnvironmentRecordRepository repository, ISubscriptionCheckService subscriptionCheck)
        {
            _repository = repository;
            _subscriptionCheck = subscriptionCheck;
        }

        public async Task<EnvironmentRecordResponseDto> SaveAsync(EnvironmentRecordRequestDto dto, User user)
        {
            await _subscriptionCheck.RequireActiveSubscriptionAsync(user);

            var aiSuggestion = dto.AiSuggestion;
            if (string.IsNullOrWhiteSpace(aiSuggestion))
            {
                aiSuggestion = "No AI suggestions available. Please ensure the data is complete.";
            }

            var record = new EnvironmentRecord
            {
                UserId = user.Id,
                CropType = dto.CropType,
                Temperature = dto.Temperature,
                Humidity = dto.Humidity,
                Moisture = dto.Moisture,
                LightIntensity = dto.LightIntensity,
                AiSuggestion = aiSuggestion,
                RecordedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(record);

            return MapToResponse(record);
        }

        public async Task<IEnumerable<EnvironmentRecordResponseDto>> GetUserRecordsAsync(User user)
        {
            await _subscriptionCheck.RequireActiveSubscriptionAsync(user);

            var records = await _repository.GetByUserIdAsync(user.Id);
            return records.Select(MapToResponse);
        }

        public async Task DeleteRecordAsync(long id, User user)
        {
            var record = await _repository.GetByIdAsync(id);
            if (record == null) throw new Exception("Record not found");

            if (record.UserId != user.Id)
            {
                throw new Exception("Unauthorized: You can only delete your own records");
            }

            await _repository.DeleteAsync(id);
        }

        private EnvironmentRecordResponseDto MapToResponse(EnvironmentRecord record)
        {
            return new EnvironmentRecordResponseDto(
                record.Id,
                record.Temperature,
                record.Humidity,
                record.Moisture,
                record.LightIntensity,
                record.AiSuggestion,
                record.CropType,
                record.RecordedAt
            );
        }
    }
}
