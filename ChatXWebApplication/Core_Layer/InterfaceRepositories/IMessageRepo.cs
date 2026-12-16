using Core_Layer.Entities;
using Core_Layer.InterfaceRepositories.IGenericRepo;

namespace Core_Layer.InterfaceRepositories
{
    public interface IMessageRepo : IRepository<Message>
    {
        public Task<List<Message>> GetMessagesByConversationIdAsync(Guid UserID,Guid ConversationID);
        public Task<List<Message>> GetAllMessagesByConversationIdAsync(Guid ConversationID);

    }
}
