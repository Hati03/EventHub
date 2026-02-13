using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Application.DTOs
{
    public record CreateEventRequest(string Name, int Seats, DateTime Date);
    public record BuyTicketRequest(Guid UserId, Guid EventId);
}

