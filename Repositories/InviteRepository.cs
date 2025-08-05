using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using invitation_api.Models;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using invitation_api.Configuration;



namespace invitation_api.Repositories
{
    public class InviteRepository
    {
        private readonly IMongoCollection<Invite> _collection;

        public InviteRepository(IOptions< MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _collection = database.GetCollection<Invite>("Invites");
        }

        public Task<List<Invite>> GetAllAsync() =>
            _collection.Find(_ => true).ToListAsync();

        public Task<Invite?> GetByIdAsync(string id) =>
            _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public Task CreateAsync(Invite invite) =>
            _collection.InsertOneAsync(invite);

        public Task UpdateAsync(string id, Invite invite) =>
            _collection.ReplaceOneAsync(x => x.Id == id, invite);

        public Task DeleteAsync(string id) =>
            _collection.DeleteOneAsync(x => x.Id == id);
    }
}