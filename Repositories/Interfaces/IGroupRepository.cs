using RealtimeChat.Models;

namespace RealtimeChat.Repositories.Interfaces
{
    public interface IGroupRepository
    {
        Task<Group?> GetByIdAsync(string id);
        Task<List<Group>> GetGroupsForUserAsync(string userId);
        Task CreateAsync(Group group);
        Task AddUserToGroupAsync(string groupId, string userId);
    }
}
