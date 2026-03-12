using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace IndoorFarmingBackend.Repositories
{
    public interface IOtpVerificationRepository
    {
        Task<OtpVerification?> GetByEmailAndOtpAsync(string email, string otp);
        Task<OtpVerification?> GetLatestByEmailAsync(string email);
        Task AddAsync(OtpVerification otpVerification);
        Task UpdateAsync(OtpVerification otpVerification);
    }

    public class OtpVerificationRepository : IOtpVerificationRepository
    {
        private readonly ApplicationDbContext _context;

        public OtpVerificationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OtpVerification?> GetByEmailAndOtpAsync(string email, string otp)
        {
            return await _context.OtpVerifications
                .FirstOrDefaultAsync(o => o.Email == email && o.Otp == otp && !o.IsUsed);
        }

        public async Task<OtpVerification?> GetLatestByEmailAsync(string email)
        {
            return await _context.OtpVerifications
                .Where(o => o.Email == email)
                .OrderByDescending(o => o.ExpiryTime)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(OtpVerification otpVerification)
        {
            await _context.OtpVerifications.AddAsync(otpVerification);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OtpVerification otpVerification)
        {
            _context.OtpVerifications.Update(otpVerification);
            await _context.SaveChangesAsync();
        }
    }
}
