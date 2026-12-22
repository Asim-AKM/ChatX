using Application_Layer.DTO_s.Response;
using Application_Layer.Services.Interfaces;
using Core_Layer.Entities;
using Core_Layer.InterfaceRepositories;
using Core_Layer.InterfaceRepositories.UnitOfWorkInterface;

namespace Application_Layer.Services.Implementation
{
    public class MessageServices : IMessageServices
    {
        private readonly IUnitOfWork _unitOfWork;
        public MessageServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<MessagesResponse>> GetMessagesOfUsersAsync(Guid UserAID, Guid UserBID, Guid? ConversationID)
        {
            if (UserAID == Guid.Empty)
                throw new ArgumentException("UserAID cannot be empty.");
            if (UserBID == Guid.Empty)
                throw new ArgumentException("UserBID cannot be empty.");

            if (ConversationID is null || ConversationID == Guid.Empty)
            {

                var conversationID = await _unitOfWork.ConversationRepo.FindPrivateConversationIdAsync(UserAID, UserBID);
                var Openmessages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserBID, conversationID.Value);

                if (Openmessages == null)
                    return new List<MessagesResponse>();
                return MapToResponse(Openmessages);
            }

            var messages = await _unitOfWork.MessageRepo.GetAllMessagesByConversationIdAsync(ConversationID!.Value);

            if (messages == null)
                return new List<MessagesResponse>();

            return MapToResponse(messages);
        }

        public async Task<MessagesResponse> MessageSent(MessagesResponse response)
        {
            if (response is null) throw new ArgumentNullException(nameof(response));
         
            if (response.ConversationID == Guid.Empty)
                throw new ArgumentException("ConversationID is required.", nameof(response));
            
            if (response.SenderID == Guid.Empty)
                throw new ArgumentException("SenderID is required.", nameof(response));
            
            if (string.IsNullOrWhiteSpace(response.Content))
                throw new ArgumentException("Content is required.", nameof(response));

            Message message = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = response.ConversationID,
                SenderId = response.SenderID,
                Content = response.Content,
                SentAt = DateTime.UtcNow
            };

            await _unitOfWork.MessageRepo.CreateAsync(message);

            var msgRes = new MessagesResponse() {
                MessageID = message.Id,
                ConversationID=message.ConversationId,
                Content=message.Content,
                SenderID=message.SenderId,
                SentAt=message.SentAt
            };
            return msgRes;

        }

        private static List<MessagesResponse> MapToResponse(List<Message> messages)
        {
            return messages.Select(m => new MessagesResponse
            {
                MessageID = m.Id,
                ConversationID = m.ConversationId,
                SenderID = m.SenderId,
                Content = m.Content,
                SentAt = m.SentAt,
                EditedAt = m.EditedAt,
                DeletedAt = m.DeletedAt
            }).ToList();
        }
    }
}
