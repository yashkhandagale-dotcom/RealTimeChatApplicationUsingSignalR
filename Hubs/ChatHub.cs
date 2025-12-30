using Microsoft.AspNetCore.SignalR;
using RealtimeChat.Models;
using RealtimeChat.Repositories;
using RealtimeChat.Repositories.Interfaces;


namespace RealtimeChat.Hubs
{
    public class ChatHub : Hub
    {

        private readonly IMessageRepository _messageRepository;

        public ChatHub(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        // Keeps track of connected users
        private static readonly Dictionary<string, string> UserConnections = new();

        public override Task OnConnectedAsync()
        {
            var userId = Context.GetHttpContext()?.Request.Headers["X-User-Id"].ToString();
            if (!string.IsNullOrEmpty(userId))
            {
                UserConnections[userId] = Context.ConnectionId;
            }

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = UserConnections.FirstOrDefault(x => x.Value == Context.ConnectionId).Key;
            if (!string.IsNullOrEmpty(userId))
            {
                UserConnections.Remove(userId);
            }

            return base.OnDisconnectedAsync(exception);
        }

        // Send message to a specific user
        public async Task SendToUser(string toUserId, string content)
        {
            var message = new ChatMessage
            {
                Type = "private",
                FromUserId = Context.GetHttpContext()?.Request.Headers["X-User-Id"].ToString()!,
                ToUserId = toUserId,
                Content = content
            };

            // 1️⃣ Save in MongoDB
            await _messageRepository.CreateAsync(message);

            // 2️⃣ Send to recipient
            if (UserConnections.TryGetValue(toUserId, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceiveMessage", message);
            }
        }


        // Send message to all connected users (broadcast)
        public async Task BroadcastMessage(string content)
        {
            var message = new ChatMessage
            {
                Type = "broadcast",
                FromUserId = Context.GetHttpContext()?.Request.Headers["X-User-Id"].ToString()!,
                Content = content
            };

            await _messageRepository.CreateAsync(message);
            await Clients.All.SendAsync("ReceiveMessage", message);
        }


        // Send message to group
        public async Task SendToGroup(string groupName, string content)
        {
            var message = new ChatMessage
            {
                Type = "group",
                FromUserId = Context.GetHttpContext()?.Request.Headers["X-User-Id"].ToString()!,
                GroupId = groupName,
                Content = content
            };

            await _messageRepository.CreateAsync(message);
            await Clients.Group(groupName).SendAsync("ReceiveMessage", message);
        }


        // Join a group
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        // Leave a group
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task<List<ChatMessage>> GetPrivateHistory(string otherUserId, int limit = 50)
        {
            var currentUserId = Context.GetHttpContext()?.Request.Headers["X-User-Id"].ToString()!;
            return await _messageRepository.GetPrivateMessagesAsync(currentUserId, otherUserId, limit);
        }

    }
}
