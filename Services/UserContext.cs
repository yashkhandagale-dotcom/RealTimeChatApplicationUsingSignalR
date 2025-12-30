using Microsoft.AspNetCore.Http;
using RealtimeChat.Services.Interfaces;

namespace RealtimeChat.Services
{
    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? UserId =>
            _httpContextAccessor.HttpContext?.Request.Headers["X-User-Id"];

        public string? Username =>
            _httpContextAccessor.HttpContext?.Request.Headers["X-Username"];
    }
}
