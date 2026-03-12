using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(long userId);
        Task AddAsync(Cart cart);
        Task UpdateAsync(Cart cart);
    }

    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _context;

        public CartRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?> GetByUserIdAsync(long userId)
        {
            return await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .Include(c => c.Items)
                .ThenInclude(i => i.MarketplaceCrop)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive);
        }

        public async Task AddAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cart cart)
        {
            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
        }
    }
}
