using Tickets.Domain.Entities;

namespace Tickets.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> CreateUser(User user, string password);
        Task<User?> GetUserByEmail(string email);
        Task<bool> CheckPassword(User user, string password);
        Task<IList<string>> GetRoles(User user);
        Task<bool> UserExistsAsync(string email);
        Task<bool> AddToRoleAsync(User user, string roleName);
    }
}