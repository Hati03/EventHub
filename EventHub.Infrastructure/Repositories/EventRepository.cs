using Microsoft.Extensions.Options;
using MongoDB.Driver;
using EventHub.Application.Interfaces;
using EventHub.Domain;
using EventHub.Infrastructure; // За Settings

public class EventRepository : IEventRepository
{
    private readonly IMongoCollection<Event> _events;

    public EventRepository(IOptionsMonitor<MongoDbSettings> options)
    {
        var client = new MongoClient(options.CurrentValue.ConnectionString);
        var db = client.GetDatabase(options.CurrentValue.DatabaseName);
        _events = db.GetCollection<Event>("Events");
    }

    public async Task CreateAsync(Event evt) => await _events.InsertOneAsync(evt);

    public async Task<Event?> GetByIdAsync(Guid id) =>
        await _events.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task UpdateAsync(Event evt) =>
        await _events.ReplaceOneAsync(x => x.Id == evt.Id, evt);

    public async Task<List<Event>> GetAllAsync() =>
        await _events.Find(_ => true).ToListAsync();
}