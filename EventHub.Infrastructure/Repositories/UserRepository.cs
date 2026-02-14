using EventHub.Application.Interfaces;
using EventHub.Domain;
using EventHub.Infrastructure;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace EventHub.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public UserRepository(IOptionsMonitor<MongoDbSettings> options)
        {
            var mongoClient = new MongoClient(options.CurrentValue.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(options.CurrentValue.DatabaseName);

            _users = mongoDatabase.GetCollection<User>("Users");
        }

        // Метод 1: Създаване на потребител
        public async Task CreateAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        // Метод 2: Намиране по ID
        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _users.Find(x => x.Id == id).FirstOrDefaultAsync();
        }
    }
}