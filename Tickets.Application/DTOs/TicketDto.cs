using System.ComponentModel.DataAnnotations;

namespace Tickets.Application.DTOs
{
    public class TicketDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public decimal EstimatedHours { get; set; }

        [Required]
        public string AssignedToUserId { get; set; } = string.Empty;
    }
}