using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Tickets.Domain.Entities;
using Tickets.Domain.Interfaces;

namespace Tickets.Infrastructure.Persistence
{
    public class TicketRepository : BaseRepository<Ticket>, ITicketRepository
    {
        public TicketRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Ticket?> FindByIdAsync(int id)
        {
            return await FindFirstOrDefaultAsync(t => t.Id == id);
        }

        // Polimorfismo: sobreescribimos GetAllAsync para agregar busqueda por titulo/descripcion
        public override async Task<IList<Ticket>> GetAllAsync(
            Expression<Func<Ticket, bool>> predicate,
            int take,
            int skip,
            string? search)
        {
            var query = _context.Set<Ticket>().Where(predicate);

            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(searchLower) ||
                    t.Description.ToLower().Contains(searchLower));
            }

            return await query.Skip(skip).Take(take).ToListAsync();
        }
    }
}