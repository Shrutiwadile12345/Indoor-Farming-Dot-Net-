using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetByIdAsync(long id);
        Task AddAsync(CartItem item);
        Task UpdateAsync(CartItem item);
        Task DeleteAsync(long id);
        Task DeleteRangeAsync(IEnumerable<CartItem> items);
    }

    public class CartItemRepository : ICartItemRepository
    {
        private readonly ApplicationDbContext _context;

        public CartItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CartItem?> GetByIdAsync(long id)
        {
            return await _context.CartItems
                .Include(i => i.Cart)
                .Include(i => i.Product)
                .Include(i => i.MarketplaceCrop)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task AddAsync(CartItem item)
        {
            await _context.CartItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CartItem item)
        {
            _context.CartItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var item = await _context.CartItems.FindAsync(id);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteRangeAsync(IEnumerable<CartItem> items)
        {
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}
