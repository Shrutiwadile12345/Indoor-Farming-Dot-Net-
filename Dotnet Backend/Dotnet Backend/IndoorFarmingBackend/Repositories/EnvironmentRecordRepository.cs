using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public interface IEnvironmentRecordRepository
    {
        Task<EnvironmentRecord?> GetByIdAsync(long id);
        Task<IEnumerable<EnvironmentRecord>> GetByUserIdAsync(long userId);
        Task AddAsync(EnvironmentRecord record);
        Task DeleteAsync(long id);
    }

    public class EnvironmentRecordRepository : IEnvironmentRecordRepository
    {
        private readonly ApplicationDbContext _context;

        public EnvironmentRecordRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EnvironmentRecord?> GetByIdAsync(long id)
        {
            return await _context.EnvironmentRecords.FindAsync(id);
        }

        public async Task<IEnumerable<EnvironmentRecord>> GetByUserIdAsync(long userId)
        {
            return await _context.EnvironmentRecords
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.RecordedAt)
                .ToListAsync();
        }

        public async Task AddAsync(EnvironmentRecord record)
        {
            await _context.EnvironmentRecords.AddAsync(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var record = await _context.EnvironmentRecords.FindAsync(id);
            if (record != null)
            {
                _context.EnvironmentRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }
    }
}
