namespace Tickets.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal EstimatedHours { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Llave foranea al usuario
        public string UserId { get; set; } = string.Empty;
    }

    public enum TicketStatus
    {
        Open,
        InProgress,
        Closed
    }
}