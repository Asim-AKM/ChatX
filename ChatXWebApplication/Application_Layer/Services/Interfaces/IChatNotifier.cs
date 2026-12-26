using Application_Layer.DTO_s.Response;

namespace Application_Layer.Services.Interfaces
{
    public interface IChatNotifier
    {
        Task NotifyMessageAsync(Guid userId, MessagesResponse message);
    }
}