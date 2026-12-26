using Application_Layer.DTO_s.Request;
using Application_Layer.DTO_s.Response;

namespace Application_Layer.Services.Interfaces
{
    public interface IMessageServices
    {
        public Task<List<MessagesResponse>> GetMessagesOfUsersAsync(Guid UserAID, Guid UserBID, Guid? ConversationID);
        Task<MessagesResponse> SendMessageAsync(Guid SenderId, SendMessageRequest request);

    }
}
