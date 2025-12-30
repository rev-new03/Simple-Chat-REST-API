using Microsoft.AspNetCore.SignalR;
using SimpleChatAPI.Data;
using SimpleChatAPI.Models;
namespace SimpleChatAPI.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDBContext _context;
        public ChatHub(AppDBContext context)
        {
            _context = context;
        }
        public async Task SendMessage(string user, string message)
        {
            var chatMessage = new ChatMessage
            {
                User = user,
                Message = message
            };
            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
