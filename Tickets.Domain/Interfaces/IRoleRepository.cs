namespace Tickets.Domain.Interfaces
{
    public interface IRoleRepository
    {
        /// <summary>Verifica si un rol existe por su nombre.</summary>
        Task<bool> RoleExistsAsync(string roleName);

        /// <summary>Crea un rol si no existe.</summary>
        Task<bool> CreateRoleAsync(string roleName);
    }
}