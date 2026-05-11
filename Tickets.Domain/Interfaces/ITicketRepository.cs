using Tickets.Domain.Entities;

namespace Tickets.Domain.Interfaces
{
    public interface ITicketRepository : IBaseRepository<Ticket>
    {
        Task<Ticket?> FindByIdAsync(int id);
    }
}
