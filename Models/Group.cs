using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RealtimeChat.Models
{
    public class Group
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string Name { get; set; } = null!;

        public List<string> MemberUserIds { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
