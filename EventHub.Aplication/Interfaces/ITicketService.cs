using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventHub.Domain;

namespace EventHub.Application.Interfaces
{
    public interface ITicketService
    {
        Task<bool> BuyTicketAsync(Guid userId, Guid eventId);
    }
}
