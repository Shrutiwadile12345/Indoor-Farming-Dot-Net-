using IndoorFarmingBackend.Data;
using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetStatsAsync();
        Task<IEnumerable<SalesDataDto>> GetSalesDataAsync();
    }

    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetStatsAsync()
        {
            var totalSales = await _context.Orders.SumAsync(o => o.TotalAmount);
            var totalOrders = await _context.Orders.CountAsync();
            var totalProducts = await _context.Products.CountAsync();
            var totalUsers = await _context.Users.CountAsync();
            var activeCrops = await _context.MarketplaceCrops.CountAsync(c => c.Status == ListingStatus.ACTIVE);

            return new DashboardStatsDto(totalSales, totalOrders, totalProducts, totalUsers, activeCrops, totalProducts);
        }

        public async Task<IEnumerable<SalesDataDto>> GetSalesDataAsync()
        {
            // Dummy data for visualization
            return await Task.FromResult(new List<SalesDataDto>
            {
                new("2024-01-01", 12000),
                new("2024-02-01", 19000),
                new("2024-03-01", 3000),
                new("2024-04-01", 5000),
                new("2024-05-01", 2000),
                new("2024-06-01", 30000),
                new("2024-07-01", 45000),
            });
        }
    }
}
