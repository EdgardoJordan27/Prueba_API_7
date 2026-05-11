using Microsoft.AspNetCore.Identity;
using Tickets.Domain.Entities;
using Tickets.Domain.Interfaces;

namespace Tickets.Infrastructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<AppIdentityUser> _userManager;

        public UserRepository(UserManager<AppIdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<User?> CreateUser(User user, string password)
        {
            var identityUser = new AppIdentityUser
            {
                UserName = user.Email,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone2 = user.Phone,
                PhoneNumber = user.Phone
            };

            var result = await _userManager.CreateAsync(identityUser, password);
            if (!result.Succeeded) return null;

            user.Id = Guid.Parse(identityUser.Id);
            return user;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            var identityUser = await _userManager.FindByEmailAsync(email);
            if (identityUser == null) return null;

            return new User
            {
                Id = Guid.Parse(identityUser.Id),
                FirstName = identityUser.FirstName,
                LastName = identityUser.LastName,
                Email = identityUser.Email ?? string.Empty,
                Phone = identityUser.Phone2
            };
        }

        public async Task<bool> CheckPassword(User user, string password)
        {
            var identityUser = await _userManager.FindByEmailAsync(user.Email);
            if (identityUser == null) return false;

            return await _userManager.CheckPasswordAsync(identityUser, password);
        }

        public async Task<IList<string>> GetRoles(User user)
        {
            var identityUser = await _userManager.FindByEmailAsync(user.Email);
            if (identityUser == null) return new List<string>();

            return await _userManager.GetRolesAsync(identityUser);
        }
        public async Task<bool> UserExistsAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null;
        }
        public async Task<bool> AddToRoleAsync(User user, string roleName)
        {
            var identityUser = await _userManager.FindByEmailAsync(user.Email);
            if (identityUser == null) return false;

            var result = await _userManager.AddToRoleAsync(identityUser, roleName);
            return result.Succeeded;
        }
    }

}