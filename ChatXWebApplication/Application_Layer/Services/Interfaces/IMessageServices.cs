using Application_Layer.DTO_s.Response;

namespace Application_Layer.Services.Interfaces
{
    public interface IMessageServices
    {
        public Task<List<MessagesResponse>> GetMessagesOfUser1Async(Guid UserAID, Guid UserBID, Guid? ConversationID);
        public Task<List<MessagesResponse>> GetMessagesOfUser2Async(Guid UserAID, Guid UserBID, Guid? ConversationID);
        public Task<List<MessagesResponse>> GetMessagesOfUsersAsync(Guid UserAID, Guid UserBID, Guid? ConversationID);

    }
}
