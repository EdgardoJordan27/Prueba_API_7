using Tickets.Application.DTOs;
using Tickets.Application.Interfaces;
using Tickets.Domain.Entities;
using Tickets.Domain.Interfaces;

namespace Tickets.Application.UseCases
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(IUserRepository userRepository, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<User?> RegisterUser(RegisterUserDto dto)
        {
            var newUser = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = dto.Password
            };

            return await _userRepository.CreateUser(newUser, dto.Password);
        }

        public async Task<string?> Login(LoginDto dto)
        {
            var user = await _userRepository.GetUserByEmail(dto.Email);
            if (user == null) return null;

            var passwordOk = await _userRepository.CheckPassword(user, dto.Password);
            if (!passwordOk) return null;

            var roles = await _userRepository.GetRoles(user);
            return _jwtService.GenerateToken(user, roles);
        }
    }
}
