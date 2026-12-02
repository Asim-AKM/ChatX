using Application_Layer.DTO_s.Response;
using Application_Layer.Services.Interfaces;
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

            if (ConversationID == Guid.Empty)
            {

                var conversationID = await _unitOfWork.ConversationRepo.FindPrivateConversationIdAsync(UserAID, UserBID);
                var Openmessages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserAID, conversationID.Value);
                if (Openmessages == null)
                    return null!;

                List<MessagesResponse> messagesResp = new List<MessagesResponse>();

                foreach (var message in Openmessages)
                {
                    MessagesResponse response = new MessagesResponse
                    {
                        MessageID = message.Id,
                        ConversationID = message.ConversationId,
                        SenderID = message.SenderId,
                        Content = message.Content,
                        SentAt = message.SentAt,
                        EditedAt = message.EditedAt,
                        DeletedAt = message.DeletedAt
                    };
                    messagesResp.Add(response);
                }

                return messagesResp;
            }

            var messages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserAID, ConversationID!.Value);

            if (messages == null)
                return null!;

            List<MessagesResponse> messagesResponse = new List<MessagesResponse>();

            foreach (var message in messages)
            {
                MessagesResponse response = new MessagesResponse
                {
                    MessageID = message.Id,
                    ConversationID = message.ConversationId,
                    SenderID = message.SenderId,
                    Content = message.Content,
                    SentAt = message.SentAt,
                    EditedAt = message.EditedAt,
                    DeletedAt = message.DeletedAt
                };
                messagesResponse.Add(response);
            }

            return messagesResponse;
        }

        public async Task<List<MessagesResponse>> GetMessagesOfUser2Async(Guid UserAID, Guid UserBID, Guid? ConversationID)
        {
            if (UserAID == Guid.Empty)
                throw new ArgumentException("UserAID cannot be empty.");
            if (UserBID == Guid.Empty)
                throw new ArgumentException("UserBID cannot be empty.");

            if (ConversationID == Guid.Empty)
            {

                var conversationID = await _unitOfWork.ConversationRepo.FindPrivateConversationIdAsync(UserAID, UserBID);
                var Openmessages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserBID, conversationID.Value);
                if (Openmessages == null)
                    return null!;

                List<MessagesResponse> messagesResp = new List<MessagesResponse>();

                foreach (var message in Openmessages)
                {
                    MessagesResponse response = new MessagesResponse
                    {
                        MessageID = message.Id,
                        ConversationID = message.ConversationId,
                        SenderID = message.SenderId,
                        Content = message.Content,
                        SentAt = message.SentAt,
                        EditedAt = message.EditedAt,
                        DeletedAt = message.DeletedAt
                    };
                    messagesResp.Add(response);
                }

                return messagesResp;
            }
            var messages = await _unitOfWork.MessageRepo.GetMessagesByConversationIdAsync(UserBID, ConversationID!.Value);

            if (messages == null)
                return null!;

            List<MessagesResponse> messagesResponse = new List<MessagesResponse>();

            foreach (var message in messages)
            {
                MessagesResponse response = new MessagesResponse
                {
                    MessageID = message.Id,
                    ConversationID = message.ConversationId,
                    SenderID = message.SenderId,
                    Content = message.Content,
                    SentAt = message.SentAt,
                    EditedAt = message.EditedAt,
                    DeletedAt = message.DeletedAt
                };
                messagesResponse.Add(response);
            }

            return messagesResponse;
        }
    }
}
