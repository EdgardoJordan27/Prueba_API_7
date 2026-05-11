using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tickets.Application.DTOs;
using Tickets.Application.UseCases;

namespace Tickets.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TicketController : ControllerBase
    {
        private readonly TicketCase _ticketCase;

        public TicketController(TicketCase ticketCase)
        {
            _ticketCase = ticketCase;
        }

        /// <summary>
        /// Crear un nuevo ticket. Requiere token JWT valido.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TicketDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Datos insuficientes." });

            var createdByUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            var ticket = await _ticketCase.AddAsync(dto, createdByUserId);

            if (ticket == null)
                return BadRequest(new { message = "No se pudo crear el ticket." });

            return Ok(new
            {
                message = "Ticket creado correctamente",
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.StartDate,
                ticket.EndDate,
                ticket.EstimatedHours,
                ticket.Status,
                ticket.UserId,
                ticket.CreatedAt
            });
        }

        /// <summary>
        /// Obtener un ticket por su ID. Requiere token JWT valido.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ticket = await _ticketCase.FindByIdAsync(id);

            if (ticket == null)
                return NotFound(new { message = "Ticket no encontrado." });

            return Ok(ticket);
        }

        /// <summary>
        /// Obtener todos los tickets con paginacion y busqueda opcional.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int take = 10,
            [FromQuery] int skip = 0,
            [FromQuery] string? search = null)
        {
            var tickets = await _ticketCase.GetAllAsync(take, skip, search);
            return Ok(tickets);
        }

        /// <summary>
        /// Borrado logico de un ticket. Requiere token JWT valido.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _ticketCase.DeleteAsync(id);

            return Ok(new
            {
                deleted = result,
                message = result ? "Ticket eliminado correctamente." : "Ticket no encontrado."
            });
        }
    }
}