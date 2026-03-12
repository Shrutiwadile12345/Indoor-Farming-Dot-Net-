using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public interface IMarketplaceCropRepository
    {
        Task<MarketplaceCrop?> GetByIdAsync(long id);
        Task<IEnumerable<MarketplaceCrop>> GetAllActiveAsync();
        Task<IEnumerable<MarketplaceCrop>> GetAllAsync();
        Task<IEnumerable<MarketplaceCrop>> GetByFarmerIdAsync(long farmerId);
        Task AddAsync(MarketplaceCrop crop);
        Task UpdateAsync(MarketplaceCrop crop);
        Task DeleteAsync(long id);
    }

    public class MarketplaceCropRepository : IMarketplaceCropRepository
    {
        private readonly ApplicationDbContext _context;

        public MarketplaceCropRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MarketplaceCrop?> GetByIdAsync(long id)
        {
            return await _context.MarketplaceCrops
                .Include(m => m.Farmer)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<MarketplaceCrop>> GetAllActiveAsync()
        {
            return await _context.MarketplaceCrops
                .Include(m => m.Farmer)
                .Where(m => m.Status == ListingStatus.ACTIVE)
                .ToListAsync();
        }

        public async Task<IEnumerable<MarketplaceCrop>> GetAllAsync()
        {
            return await _context.MarketplaceCrops
                .Include(m => m.Farmer)
                .ToListAsync();
        }

        public async Task<IEnumerable<MarketplaceCrop>> GetByFarmerIdAsync(long farmerId)
        {
            return await _context.MarketplaceCrops
                .Where(m => m.FarmerId == farmerId)
                .ToListAsync();
        }

        public async Task AddAsync(MarketplaceCrop crop)
        {
            await _context.MarketplaceCrops.AddAsync(crop);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MarketplaceCrop crop)
        {
            _context.MarketplaceCrops.Update(crop);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var crop = await _context.MarketplaceCrops.FindAsync(id);
            if (crop != null)
            {
                _context.MarketplaceCrops.Remove(crop);
                await _context.SaveChangesAsync();
            }
        }
    }
}
