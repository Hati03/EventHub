using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventHub.Domain;

namespace EventHub.Application.Interfaces
{
    public interface IEventRepository
    {
        Task<Event?> GetByIdAsync(Guid id);
        Task CreateAsync(Event evt);
        Task UpdateAsync(Event evt);
        Task<List<Event>> GetAllAsync();
    }
}
