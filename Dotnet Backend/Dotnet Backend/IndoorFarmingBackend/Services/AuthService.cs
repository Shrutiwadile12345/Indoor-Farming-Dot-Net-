using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Repositories;
using IndoorFarmingBackend.Models;
using BCrypt.Net;


namespace IndoorFarmingBackend.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(IUserRepository userRepository, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            if (!user.IsVerified)
            {
                throw new UnauthorizedAccessException("Account not verified. Please verify your email first.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            var token = _jwtService.GenerateToken(user);

            var userDto = new UserResponseDto(
                user.Id,
                user.Name,
                user.Email,
                user.Role.ToString(),
                user.MobileNumber,
                user.IsVerified,
                user.CreatedAt
            );

            return new AuthResponseDto(token, userDto);
        }
    }
}
