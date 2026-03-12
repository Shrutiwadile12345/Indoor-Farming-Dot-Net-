using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;
using Razorpay.Api;

namespace IndoorFarmingBackend.Services
{
    public interface IPaymentService
    {
        Task<RazorpayOrderResponseDto> CreateOrderAsync(CreateOrderRequestDto dto);
        bool VerifyPayment(PaymentVerificationDto dto);
        Task<SubscriptionVerificationResponseDto> VerifySubscriptionAsync(PaymentVerificationDto dto, long planId, User user);
    }

    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IUserSubscriptionRepository _userSubscriptionRepository;
        private readonly IJwtService _jwtService;
        private readonly IndoorFarmingBackend.Data.ApplicationDbContext _context;

        public PaymentService(
            IConfiguration configuration, 
            IUserRepository userRepository, 
            IUserSubscriptionRepository userSubscriptionRepository, 
            IJwtService jwtService,
            IndoorFarmingBackend.Data.ApplicationDbContext context)
        {
            _configuration = configuration;
            _userRepository = userRepository;
            _userSubscriptionRepository = userSubscriptionRepository;
            _jwtService = jwtService;
            _context = context;
        }

        public Task<RazorpayOrderResponseDto> CreateOrderAsync(CreateOrderRequestDto dto)
        {
            var keyId = _configuration["Razorpay:KeyId"];
            var keySecret = _configuration["Razorpay:KeySecret"];

            RazorpayClient client = new RazorpayClient(keyId, keySecret);

            Dictionary<string, object> options = new Dictionary<string, object>
            {
                { "amount", dto.Amount }, // Amount in paise
                { "currency", dto.Currency },
                { "receipt", dto.Receipt }
            };

            Razorpay.Api.Order order = client.Order.Create(options);

            return Task.FromResult(new RazorpayOrderResponseDto(
                order["id"].ToString(),
                long.Parse(order["amount"].ToString()),
                order["currency"].ToString(),
                order["status"].ToString(),
                keyId // Return KeyId to frontend
            ));
        }

        public bool VerifyPayment(PaymentVerificationDto dto)
        {
            var keySecret = _configuration["Razorpay:KeySecret"];
            
            Dictionary<string, string> attributes = new Dictionary<string, string>
            {
                { "razorpay_order_id", dto.RazorpayOrderId },
                { "razorpay_payment_id", dto.RazorpayPaymentId },
                { "razorpay_signature", dto.RazorpaySignature }
            };

            try
            {
                Utils.verifyPaymentSignature(attributes);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<SubscriptionVerificationResponseDto> VerifySubscriptionAsync(PaymentVerificationDto dto, long planId, User user)
        {
            if (!VerifyPayment(dto))
            {
                return new SubscriptionVerificationResponseDto(false, "Invalid payment signature", null, null);
            }

            var plan = await _context.SubscriptionPlans.FindAsync(planId);
            if (plan == null)
            {
                return new SubscriptionVerificationResponseDto(false, "Invalid subscription plan", null, null);
            }

            // Upgrade User Role
            var dbUser = await _userRepository.GetByIdAsync(user.Id);
            if (dbUser == null) return new SubscriptionVerificationResponseDto(false, "User not found", null, null);

            if (dbUser.Role == Role.REGISTERED_USER) dbUser.Role = Role.SUBSCRIBED_USER;
            else if (dbUser.Role == Role.VENDOR) dbUser.Role = Role.SUBSCRIBED_VENDOR;

            await _userRepository.UpdateAsync(dbUser);

            // Create UserSubscription entry
            var subscription = new UserSubscription
            {
                UserId = dbUser.Id,
                SubscriptionPlanId = plan.Id,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(plan.DurationInDays)),
                Status = "ACTIVE"
            };

            await _userSubscriptionRepository.AddAsync(subscription);

            // Generate New Token with updated role
            var newToken = _jwtService.GenerateToken(dbUser);
            var userDto = new UserResponseDto(
                dbUser.Id,
                dbUser.Name,
                dbUser.Email,
                dbUser.Role.ToString(),
                dbUser.MobileNumber,
                dbUser.IsVerified,
                dbUser.CreatedAt
            );

            return new SubscriptionVerificationResponseDto(true, "Subscription verified successfully", newToken, userDto);
        }
    }
}
