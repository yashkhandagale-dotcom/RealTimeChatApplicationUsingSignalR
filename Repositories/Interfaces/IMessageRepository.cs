using RealtimeChat.Models;

namespace RealtimeChat.Repositories.Interfaces
{
    public interface IMessageRepository
    {
        Task CreateAsync(ChatMessage message);

        Task<List<ChatMessage>> GetPrivateMessagesAsync(
            string user1Id,
            string user2Id,
            int limit = 50);

        Task<List<ChatMessage>> GetGroupMessagesAsync(
            string groupId,
            int limit = 50);

        Task<List<ChatMessage>> GetBroadcastMessagesAsync(
            int limit = 50);
    }
}
