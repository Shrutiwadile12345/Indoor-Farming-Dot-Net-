using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface IFeedbackService
    {
        Task<FeedbackResponseDto> CreateFeedbackAsync(long userId, FeedbackRequestDto dto);
        Task<IEnumerable<FeedbackResponseDto>> GetAllFeedbackAsync();
        Task<IEnumerable<FeedbackResponseDto>> GetPositiveFeedbackAsync();
    }

    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly IUserRepository _userRepository;

        public FeedbackService(IFeedbackRepository feedbackRepository, IUserRepository userRepository)
        {
            _feedbackRepository = feedbackRepository;
            _userRepository = userRepository;
        }

        public async Task<FeedbackResponseDto> CreateFeedbackAsync(long userId, FeedbackRequestDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new Exception("User not found");

            var feedback = new Feedback
            {
                UserId = userId,
                Message = dto.Message,
                Rating = dto.Rating,
                CreatedAt = DateTime.UtcNow
            };

            await _feedbackRepository.AddAsync(feedback);

            return MapToResponse(feedback, user.Name);
        }

        public async Task<IEnumerable<FeedbackResponseDto>> GetAllFeedbackAsync()
        {
            var feedbacks = await _feedbackRepository.GetAllAsync();
            return feedbacks.Select(f => MapToResponse(f, f.User?.Name ?? "Unknown"));
        }

        public async Task<IEnumerable<FeedbackResponseDto>> GetPositiveFeedbackAsync()
        {
            var feedbacks = await _feedbackRepository.GetAllAsync();
            return feedbacks
                .Where(f => f.Rating >= 4)
                .Select(f => MapToResponse(f, f.User?.Name ?? "Unknown"));
        }

        private FeedbackResponseDto MapToResponse(Feedback feedback, string userName)
        {
            return new FeedbackResponseDto(
                feedback.Id,
                userName,
                feedback.Message,
                feedback.Rating,
                feedback.CreatedAt
            );
        }
    }
}
