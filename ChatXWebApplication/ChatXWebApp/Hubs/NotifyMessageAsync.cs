using Application_Layer.DTO_s.Response;
using Application_Layer.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ChatXWebApp.Hubs
{
    public class SignalRChatNotifier : IChatNotifier
    {
        private readonly IHubContext<ChatHub> _hub;

        public SignalRChatNotifier(IHubContext<ChatHub> hub)
        {
            _hub = hub;
        }

        public Task NotifyMessageAsync(Guid userId, MessagesResponse message)
        {
            return _hub.Clients.User(userId.ToString()).SendAsync("ReceiveMessage", message);
        }
    }
}