using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RealtimeChat.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)] 
        public string Id { get; set; } = null!;


        public string Username { get; set; } = null!;

        public string Role { get; set; } = "User"; // User | Admin

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
