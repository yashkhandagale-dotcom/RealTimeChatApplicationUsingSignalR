using RealtimeChat.Models;

namespace RealtimeChat.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(string id);
        Task<User?> GetByUsernameAsync(string username);
        Task CreateAsync(User user);
        Task<List<User>> GetAllAsync();
    }
}
