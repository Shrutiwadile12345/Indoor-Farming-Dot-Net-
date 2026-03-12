using IndoorFarmingBackend.Data;
using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Services
{
    public interface IAdminService
    {
        Task<AdminStatsDto> GetAdminStatsAsync();
        Task<IEnumerable<VendorRequestResponseDto>> GetPendingVendorRequestsAsync();
        Task ApproveVendorRequestAsync(long requestId);
        Task RejectVendorRequestAsync(long requestId);
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
    }

    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly IVendorRequestRepository _vendorRequestRepository;
        private readonly IUserRepository _userRepository;

        public AdminService(ApplicationDbContext context, IVendorRequestRepository vendorRequestRepository, IUserRepository userRepository)
        {
            _context = context;
            _vendorRequestRepository = vendorRequestRepository;
            _userRepository = userRepository;
        }

        public async Task<AdminStatsDto> GetAdminStatsAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalVendors = await _context.Users.CountAsync(u => u.Role == Role.VENDOR || u.Role == Role.SUBSCRIBED_VENDOR);
            var subscribedUsers = await _context.Users.CountAsync(u => u.Role == Role.SUBSCRIBED_USER);
            var subscribedVendors = await _context.Users.CountAsync(u => u.Role == Role.SUBSCRIBED_VENDOR);

            // Mock registration data for the last 7 days
            var registrations = new List<RegistrationDataDto>();
            for (int i = 6; i >= 0; i--)
            {
                var date = DateTime.UtcNow.Date.AddDays(-i);
                var nextDate = date.AddDays(1);
                var count = await _context.Users.CountAsync(u => u.CreatedAt >= date && u.CreatedAt < nextDate);
                registrations.Add(new RegistrationDataDto(date, count));
            }

            return new AdminStatsDto(totalUsers, subscribedUsers, totalVendors, subscribedVendors, registrations);
        }

        public async Task<IEnumerable<VendorRequestResponseDto>> GetPendingVendorRequestsAsync()
        {
            var requests = await _vendorRequestRepository.GetAllPendingAsync();
            return requests.Select(MapToResponse);
        }

        public async Task ApproveVendorRequestAsync(long requestId)
        {
            var request = await _vendorRequestRepository.GetByIdAsync(requestId);
            if (request == null) throw new Exception("Request not found");

            request.IsProcessed = true;
            request.IsApproved = true;
            await _vendorRequestRepository.UpdateAsync(request);

            if (request.User != null)
            {
                request.User.Role = Role.VENDOR;
                await _userRepository.UpdateAsync(request.User);
            }
        }

        public async Task RejectVendorRequestAsync(long requestId)
        {
            var request = await _vendorRequestRepository.GetByIdAsync(requestId);
            if (request == null) throw new Exception("Request not found");

            request.IsProcessed = true;
            request.IsApproved = false;
            await _vendorRequestRepository.UpdateAsync(request);
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            return users.Select(u => new UserResponseDto(
                u.Id,
                u.Name,
                u.Email,
                u.Role.ToString(),
                u.MobileNumber,
                u.IsVerified,
                u.CreatedAt
            ));
        }

        private VendorRequestResponseDto MapToResponse(VendorRequest request)
        {
            return new VendorRequestResponseDto(
                request.Id,
                request.User?.Name ?? "Unknown",
                request.User?.Email ?? "Unknown",
                request.ShopName,
                request.Description,
                request.ContactEmail,
                request.ContactPhone,
                request.Address,
                request.GstNumber,
                request.RequestedAt,
                request.IsProcessed,
                request.IsApproved
            );
        }
    }
}
