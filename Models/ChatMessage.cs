using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RealtimeChat.Models
{
    public class ChatMessage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string Type { get; set; } = null!;
        // private | group | broadcast

        public string FromUserId { get; set; } = null!;

        public string? ToUserId { get; set; } // private chat

        public string? GroupId { get; set; } // group chat

        public string Content { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
