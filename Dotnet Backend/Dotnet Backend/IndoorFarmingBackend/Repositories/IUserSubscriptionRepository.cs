using IndoorFarmingBackend.Models;

namespace IndoorFarmingBackend.Repositories
{
    public interface IUserSubscriptionRepository
    {
        Task AddAsync(UserSubscription subscription);
        Task<UserSubscription?> GetByUserIdAsync(long userId);
    }
}
