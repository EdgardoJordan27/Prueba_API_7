using Tickets.Domain.Entities;

namespace Tickets.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user, IList<string> roles);
    }
}