using Microsoft.AspNetCore.Mvc;
using RealtimeChat.Models;
using RealtimeChat.Repositories.Interfaces;

namespace RealtimeChat.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public AuthController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
                return BadRequest("Username is required");

            var user = await _userRepository.GetByUsernameAsync(request.Username);

            if (user == null)
            {
                user = new User
                {
                    Username = request.Username
                };

                await _userRepository.CreateAsync(user);
            }

            return Ok(new
            {
                user.Id,
                user.Username
            });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
    }
}
