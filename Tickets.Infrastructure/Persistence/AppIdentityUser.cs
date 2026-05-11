using Microsoft.AspNetCore.Identity;

namespace Tickets.Infrastructure.Persistence
{
    public class AppIdentityUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone2 { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
    }
}