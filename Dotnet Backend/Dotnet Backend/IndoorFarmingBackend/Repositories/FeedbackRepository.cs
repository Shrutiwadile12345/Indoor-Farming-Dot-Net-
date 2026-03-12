using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public interface IFeedbackRepository
    {
        Task AddAsync(Feedback feedback);
        Task<IEnumerable<Feedback>> GetAllAsync();
    }

    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly ApplicationDbContext _context;

        public FeedbackRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Feedback feedback)
        {
            await _context.Feedbacks.AddAsync(feedback);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Feedback>> GetAllAsync()
        {
            return await _context.Feedbacks
                .Include(f => f.User) // Include User to show who gave feedback
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }
    }
}
