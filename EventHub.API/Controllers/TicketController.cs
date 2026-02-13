using Microsoft.AspNetCore.Mvc;
using EventHub.Application.DTOs;
using EventHub.Application.Interfaces;

namespace EventHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _service;

        public TicketController(ITicketService service)
        {
            _service = service;
        }

        [HttpPost("buy")]
        public async Task<IActionResult> BuyTicket([FromBody] BuyTicketRequest request)
        {
            try
            {
                var success = await _service.BuyTicketAsync(request.UserId, request.EventId);
                if (!success) return BadRequest("Няма свободни места!");
                return Ok("Билетът е закупен успешно.");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}