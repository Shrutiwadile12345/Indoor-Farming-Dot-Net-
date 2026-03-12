using IndoorFarmingBackend.Data;
using IndoorFarmingBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public class UserSubscriptionRepository : IUserSubscriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public UserSubscriptionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserSubscription subscription)
        {
            await _context.UserSubscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();
        }

        public async Task<UserSubscription?> GetByUserIdAsync(long userId)
        {
            return await _context.UserSubscriptions
                .Include(s => s.SubscriptionPlan)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }
    }
}
