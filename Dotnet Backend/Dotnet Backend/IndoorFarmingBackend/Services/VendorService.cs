using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface IVendorService
    {
        Task ApplyForVendorAsync(VendorApplyRequestDto dto, User user);
    }

    public class VendorService : IVendorService
    {
        private readonly IVendorRequestRepository _vendorRequestRepository;

        public VendorService(IVendorRequestRepository vendorRequestRepository)
        {
            _vendorRequestRepository = vendorRequestRepository;
        }

        public async Task ApplyForVendorAsync(VendorApplyRequestDto dto, User user)
        {
            var request = new VendorRequest
            {
                UserId = user.Id,
                ShopName = dto.ShopName,
                Description = dto.Description,
                ContactEmail = dto.ContactEmail,
                ContactPhone = dto.ContactPhone,
                Address = dto.Address,
                GstNumber = dto.GstNumber,
                RequestedAt = DateTime.UtcNow,
                IsProcessed = false,
                IsApproved = false
            };

            await _vendorRequestRepository.AddAsync(request);
        }
    }
}
