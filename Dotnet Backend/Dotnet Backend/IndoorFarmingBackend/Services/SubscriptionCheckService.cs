using IndoorFarmingBackend.Data;
using IndoorFarmingBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Services
{
    public interface ISubscriptionCheckService
    {
        Task<bool> HasActiveSubscriptionAsync(User user);
        Task RequireActiveSubscriptionAsync(User user);
    }

    public class SubscriptionCheckService : ISubscriptionCheckService
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionCheckService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasActiveSubscriptionAsync(User user)
        {
            if (user.Role == Role.ADMIN) return true;

            var activeSub = await _context.UserSubscriptions
                .AnyAsync(s => s.UserId == user.Id && 
                               s.Status == "ACTIVE" && 
                               s.EndDate >= DateOnly.FromDateTime(DateTime.UtcNow));
            
            return activeSub;
        }

        public async Task RequireActiveSubscriptionAsync(User user)
        {
            if (!await HasActiveSubscriptionAsync(user))
            {
                throw new Exception("Active subscription required for this feature.");
            }
        }
    }
}
