using Core_Layer.Entities;

namespace Core_Layer.InterfaceRepositories
{
    public interface IMessageRepo
    {
        public Task<List<Message>> GetMessagesByConversationIdAsync(Guid UserID,Guid ConversationID);
        public Task<List<Message>> GetAllMessagesByConversationIdAsync(Guid ConversationID);

    }
}
