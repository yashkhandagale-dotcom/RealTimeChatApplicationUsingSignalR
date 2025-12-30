using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RealtimeChat.Configurations;
using RealtimeChat.Models;

namespace RealtimeChat.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class ModelTestController : ControllerBase
    {
        private readonly IMongoDatabase _db;

        public ModelTestController(
            IMongoClient client,
            IOptions<MongoDbSettings> settings)
        {
            _db = client.GetDatabase(settings.Value.DatabaseName);
        }

        [HttpGet("user")]
        public async Task<IActionResult> TestUser()
        {
            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Username = "test-user",
                Role = "User"
            };

            var collection = _db.GetCollection<User>("users");
            await collection.InsertOneAsync(user);

            var result = await collection
                .Find(u => u.Id == user.Id)
                .FirstOrDefaultAsync();

            return Ok(result);
        }

        [HttpGet("message")]
        public async Task<IActionResult> TestMessage()
        {
            var msg = new ChatMessage
            {
                Type = "private",
                FromUserId = "user-1",
                ToUserId = "user-2",
                Content = "Hello Mongo!"
            };

            var collection = _db.GetCollection<ChatMessage>("messages");
            await collection.InsertOneAsync(msg);

            var result = await collection
                .Find(m => m.Id == msg.Id)
                .FirstOrDefaultAsync();

            return Ok(result);
        }
    }
}
