using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;

namespace IndoorFarmingBackend.Services
{
    public interface IOtpService
    {
        Task GenerateOtpAsync(string email);
        Task<bool> VerifyOtpAsync(string email, string otp);
    }

    public class OtpService : IOtpService
    {
        private readonly IOtpVerificationRepository _otpRepository;
        private readonly IMailService _mailService;

        public OtpService(IOtpVerificationRepository otpRepository, IMailService mailService)
        {
            _otpRepository = otpRepository;
            _mailService = mailService;
        }

        public async Task GenerateOtpAsync(string email)
        {
            var otp = new Random().Next(100000, 999999).ToString();

            var verification = new OtpVerification
            {
                Email = email,
                Otp = otp,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false
            };

            await _otpRepository.AddAsync(verification);
            _mailService.SendOtpEmail(email, otp);
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            var verification = await _otpRepository.GetByEmailAndOtpAsync(email, otp);
            
            if (verification == null)
            {
                throw new Exception("Invalid OTP");
            }

            if (verification.IsUsed || verification.ExpiryTime < DateTime.UtcNow)
            {
                throw new Exception("OTP expired or already used");
            }

            verification.IsUsed = true;
            await _otpRepository.UpdateAsync(verification);
            return true;
        }
    }
}
