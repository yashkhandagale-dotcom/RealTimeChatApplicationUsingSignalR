using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RealtimeChat.Models;
using RealtimeChat.Configurations;
using RealtimeChat.Repositories.Interfaces;

namespace RealtimeChat.Repositories
{
    public class GroupRepository : IGroupRepository
    {
        private readonly IMongoCollection<Group> _groups;

        public GroupRepository(
            IMongoClient client,
            IOptions<MongoDbSettings> settings)
        {
            var db = client.GetDatabase(settings.Value.DatabaseName);
            _groups = db.GetCollection<Group>("groups");
        }

        public async Task CreateAsync(Group group)
        {
            await _groups.InsertOneAsync(group);
        }

        public async Task<Group?> GetByIdAsync(string id)
        {
            return await _groups.Find(g => g.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Group>> GetGroupsForUserAsync(string userId)
        {
            return await _groups
                .Find(g => g.MemberUserIds.Contains(userId))
                .ToListAsync();
        }

        public async Task AddUserToGroupAsync(string groupId, string userId)
        {
            var update = Builders<Group>.Update.AddToSet(g => g.MemberUserIds, userId);
            await _groups.UpdateOneAsync(g => g.Id == groupId, update);
        }
    }
}
