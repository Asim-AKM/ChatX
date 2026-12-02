using Application_Layer.DTO_s.Response;
using Application_Layer.Services.Interfaces;
using Core_Layer.Entities;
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

        public async Task<List<MessagesResponse>> GetMessagesOfUser1Async(Guid UserAID, Guid UserBID, Guid? ConversationID)
        {
            if (UserAID == Guid.Empty)
                throw new ArgumentException("UserAID cannot be empty.");
            if (UserBID == Guid.Empty)
                throw new ArgumentException("UserBID cannot be empty.");

            if (ConversationID is null || ConversationID == Guid.Empty)
            {

                var conversationID = await _unitOfWork.ConversationRepo.FindPrivateConversationIdAsync(UserAID, UserBID);
                var Openmessages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserAID, conversationID.Value);
                if (Openmessages == null)
                    return new List<MessagesResponse>();
                return MapToResponse(Openmessages);
            }

            var messages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserAID, ConversationID!.Value);

            if (messages == null)
                return new List<MessagesResponse>();

            return MapToResponse(messages);
        }

        public async Task<List<MessagesResponse>> GetMessagesOfUser2Async(Guid UserAID, Guid UserBID, Guid? ConversationID)
        {
            if (UserAID == Guid.Empty)
                throw new ArgumentException("UserAID cannot be empty.");
            if (UserBID == Guid.Empty)
                throw new ArgumentException("UserBID cannot be empty.");

            if (ConversationID is null || ConversationID == Guid.Empty)
            {

                var conversationID = await _unitOfWork.ConversationRepo.FindPrivateConversationIdAsync(UserAID, UserBID);
                var Openmessages = await _unitOfWork.MessageRepo.GetAllMessagesByConversationIdAsync(conversationID.Value);
                if (Openmessages == null)
                    return new List<MessagesResponse>();
                return MapToResponse(Openmessages);
            }

            var messages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserBID, ConversationID!.Value);

            if (messages == null)
                return new List<MessagesResponse>();

            return MapToResponse(messages);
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
