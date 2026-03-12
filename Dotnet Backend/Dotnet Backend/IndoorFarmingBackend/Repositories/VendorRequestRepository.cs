using IndoorFarmingBackend.Data;
using IndoorFarmingBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public interface IVendorRequestRepository
    {
        Task<VendorRequest?> GetByIdAsync(long id);
        Task<IEnumerable<VendorRequest>> GetAllPendingAsync();
        Task AddAsync(VendorRequest request);
        Task UpdateAsync(VendorRequest request);
    }

    public class VendorRequestRepository : IVendorRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public VendorRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<VendorRequest?> GetByIdAsync(long id)
        {
            return await _context.VendorRequests
                .Include(vr => vr.User)
                .FirstOrDefaultAsync(vr => vr.Id == id);
        }

        public async Task<IEnumerable<VendorRequest>> GetAllPendingAsync()
        {
            return await _context.VendorRequests
                .Include(vr => vr.User)
                .Where(vr => !vr.IsProcessed)
                .OrderByDescending(vr => vr.RequestedAt)
                .ToListAsync();
        }

        public async Task AddAsync(VendorRequest request)
        {
            await _context.VendorRequests.AddAsync(request);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(VendorRequest request)
        {
            _context.VendorRequests.Update(request);
            await _context.SaveChangesAsync();
        }
    }
}
