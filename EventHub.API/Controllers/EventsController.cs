using Mapster;
using Microsoft.AspNetCore.Mvc;
using EventHub.Application.DTOs;
using EventHub.Application.Interfaces;
using EventHub.Domain;

namespace EventHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventRepository _repo;

        public EventsController(IEventRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventRequest request)
        {
            // Ръчен мапинг или с Mapster
            var evt = new Event
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                AvailableSeats = request.Seats,
                Date = request.Date
            };

            await _repo.CreateAsync(evt);
            return Ok(evt);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());
    }
}