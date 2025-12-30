using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RealtimeChat.Configurations;
using RealtimeChat.Models;
using RealtimeChat.Repositories.Interfaces;

namespace RealtimeChat.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly IMongoCollection<ChatMessage> _messages;

        public MessageRepository(
            IMongoClient client,
            IOptions<MongoDbSettings> settings)
        {
            var db = client.GetDatabase(settings.Value.DatabaseName);
            _messages = db.GetCollection<ChatMessage>("messages");
        }

        public async Task CreateAsync(ChatMessage message)
        {
            await _messages.InsertOneAsync(message);
        }

        public async Task<List<ChatMessage>> GetPrivateMessagesAsync(
            string user1Id,
            string user2Id,
            int limit = 50)
        {
            return await _messages
                .Find(m =>
                    m.Type == "private" &&
                    ((m.FromUserId == user1Id && m.ToUserId == user2Id) ||
                     (m.FromUserId == user2Id && m.ToUserId == user1Id)))
                .SortByDescending(m => m.CreatedAt)
                .Limit(limit)
                .ToListAsync();
        }

        public async Task<List<ChatMessage>> GetGroupMessagesAsync(
            string groupId,
            int limit = 50)
        {
            return await _messages
                .Find(m => m.Type == "group" && m.GroupId == groupId)
                .SortByDescending(m => m.CreatedAt)
                .Limit(limit)
                .ToListAsync();
        }

        public async Task<List<ChatMessage>> GetBroadcastMessagesAsync(
            int limit = 50)
        {
            return await _messages
                .Find(m => m.Type == "broadcast")
                .SortByDescending(m => m.CreatedAt)
                .Limit(limit)
                .ToListAsync();
        }
    }
}
