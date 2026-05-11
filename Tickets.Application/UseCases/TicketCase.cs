using Tickets.Application.DTOs;
using Tickets.Domain.Entities;
using Tickets.Domain.Interfaces;

namespace Tickets.Application.UseCases
{
    public class TicketCase
    {
        private readonly ITicketRepository _ticketRepository;

        public TicketCase(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<Ticket?> AddAsync(TicketDto dto, string createdByUserId)
        {
            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description ?? string.Empty,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                EstimatedHours = dto.EstimatedHours,
                UserId = dto.AssignedToUserId,
                Status = TicketStatus.Open,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            return await _ticketRepository.AddAsync(ticket);
        }

        public async Task<Ticket?> FindByIdAsync(int id)
        {
            return await _ticketRepository.FindByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ticket = await _ticketRepository.FindByIdAsync(id);
            if (ticket == null) return false;

            ticket.IsDeleted = true;
            return await _ticketRepository.DeleteAsync(ticket);
        }

        public async Task<IList<Ticket>> GetAllAsync(int take, int skip, string? search)
        {
            return await _ticketRepository.GetAllAsync(
                t => !t.IsDeleted,
                take,
                skip,
                search);
        }
    }
}