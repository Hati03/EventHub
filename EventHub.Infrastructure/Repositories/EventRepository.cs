using EventHub.Application.Interfaces;
using EventHub.Domain;
using EventHub.Infrastructure; // Тук трябва да е MongoDbSettings
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EventHub.Infrastructure.Repositories
{
    public class EventRepository : IEventRepository
    {
        // Това е връзката с колекцията в Монго
        private readonly IMongoCollection<Event> _events;

        // Конструктор с настройките (IOptionsMonitor)
        public EventRepository(IOptionsMonitor<MongoDbSettings> options)
        {
            var mongoClient = new MongoClient(options.CurrentValue.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(options.CurrentValue.DatabaseName);

            _events = mongoDatabase.GetCollection<Event>("Events");
        }

        // Метод 1: Създаване на събитие
        public async Task CreateAsync(Event evt)
        {
            await _events.InsertOneAsync(evt);
        }

        // Метод 2: Взимане на всички събития
        public async Task<List<Event>> GetAllAsync()
        {
            return await _events.Find(_ => true).ToListAsync();
        }

        // Метод 3: Взимане на едно събитие по ID
        public async Task<Event?> GetByIdAsync(Guid id)
        {
            return await _events.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        // Метод 4: Обновяване (важно за намаляването на местата)
        public async Task UpdateAsync(Event evt)
        {
            await _events.ReplaceOneAsync(x => x.Id == evt.Id, evt);
        }
    }
}