using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Models;
using IndoorFarmingBackend.Repositories;
using BCrypt.Net;


namespace IndoorFarmingBackend.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<UserResponseDto> GetByEmailAsync(string email);
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
        Task VerifyUserAsync(string email);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            if (await _userRepository.ExistsByEmailAsync(dto.Email))
            {
                throw new Exception("Email already exists");
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = Enum.TryParse<Role>(dto.Role, true, out var role) ? role : Role.REGISTERED_USER,
                IsVerified = false
            };

            await _userRepository.AddAsync(user);

            return MapToResponse(user);
        }

        public async Task<UserResponseDto> GetByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) throw new Exception("User not found");
            return MapToResponse(user);
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToResponse);
        }

        public async Task VerifyUserAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) throw new Exception("User not found");
            user.IsVerified = true;
            await _userRepository.UpdateAsync(user);
        }

        private UserResponseDto MapToResponse(User user)
        {
            return new UserResponseDto(
                user.Id,
                user.Name,
                user.Email,
                user.Role.ToString(),
                user.MobileNumber,
                user.IsVerified,
                user.CreatedAt
            );
        }
    }
}
