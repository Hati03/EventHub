using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventHub.Application.Interfaces;

namespace EventHub.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly IEventRepository _eventRepo;
        private readonly IUserRepository _userRepo;

        public TicketService(IEventRepository eventRepo, IUserRepository userRepo)
        {
            _eventRepo = eventRepo;
            _userRepo = userRepo;
        }

        public async Task<bool> BuyTicketAsync(Guid userId, Guid eventId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) throw new Exception("Потребителят не съществува.");

            var evt = await _eventRepo.GetByIdAsync(eventId);
            if (evt == null) throw new Exception("Събитието не е намерено.");

            // Бизнес логика: Има ли места?
            if (evt.AvailableSeats <= 0) return false;

            // Намаляваме местата
            evt.AvailableSeats--;

            await _eventRepo.UpdateAsync(evt);
            return true;
        }
    }
}
