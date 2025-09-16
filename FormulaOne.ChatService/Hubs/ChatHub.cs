using System.Threading.Tasks;
using FormulaOne.ChatService.DataService;
using FormulaOne.ChatService.Models;
using Microsoft.AspNetCore.SignalR;

namespace FormulaOne.ChatService.ChatHub
{
    public class ChatHub : Hub
    {
        private readonly SharedDb _shared;

        public ChatHub(SharedDb shared)
        {
            _shared = shared;
        }

        public async Task JoinSpecificChatRoom(UserConnection conn)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, conn.ChatRoom);
            _shared.Connections[Context.ConnectionId] = conn;

            // Broadcast join message to EVERYONE in the same room
            await Clients.Group(conn.ChatRoom)
                .SendAsync("UserJoined", "admin", $"{conn.UserName} has joined the chat.");
        }

        public async Task SendMessage(string msg)
        {
            if (_shared.Connections.TryGetValue(Context.ConnectionId, out UserConnection conn))
            {
                await Clients.Group(conn.ChatRoom)
                    .SendAsync("ReceiveMessage", conn.UserName, msg);
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_shared.Connections.TryRemove(Context.ConnectionId, out UserConnection conn))
            {
                await Clients.Group(conn.ChatRoom)
                    .SendAsync("UserLeft", "admin", $"{conn.UserName} has left the chat.");
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
