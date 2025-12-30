using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RealtimeChat.Configurations;

namespace RealtimeChat.Api.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        private readonly IMongoClient _mongoClient;
        private readonly MongoDbSettings _settings;

        public HealthController(
            IMongoClient mongoClient,
            IOptions<MongoDbSettings> settings)
        {
            _mongoClient = mongoClient;
            _settings = settings.Value;
        }

        [HttpGet("mongo")]
        public async Task<IActionResult> CheckMongo()
        {
            try
            {
                var database = _mongoClient.GetDatabase(_settings.DatabaseName);
                await database.RunCommandAsync((Command<dynamic>)"{ping:1}");

                return Ok("MongoDB is connected ✅");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"MongoDB connection failed ❌: {ex.Message}");
            }
        }
    }
}
