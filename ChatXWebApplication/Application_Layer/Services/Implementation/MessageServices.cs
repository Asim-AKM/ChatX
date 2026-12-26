using Application_Layer.Conversation;
using Application_Layer.DTO_s.Request;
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
        private readonly IConversationAccessGuard _guard;
        private readonly IChatNotifier _notifier;
        public MessageServices(IUnitOfWork unitOfWork,
            IConversationAccessGuard guard,
            IChatNotifier notifier)
        {
            _unitOfWork = unitOfWork;
            _guard = guard;
            _notifier = notifier;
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

        public async Task<MessagesResponse> SendMessageAsync(Guid SenderId, SendMessageRequest request)
        {
            if (SenderId == Guid.Empty) throw new UnauthorizedAccessException(nameof(request));
            var content = request.Content?.Trim();
            if (request.ConversationId == Guid.Empty)
                throw new ArgumentException("ConversationId is required.");
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Message cannot be empty.");
            if (content.Length > 2000)
                throw new ArgumentException("Message is too long.");

            // ensure user is active 
            await _guard.EnsureActiveMemberAsync(request.ConversationId, SenderId);

            Message message = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = request.ConversationId,
                SenderId = SenderId,
                Content = content,
                SentAt = DateTime.UtcNow
            };

            // save the message 
            await _unitOfWork.MessageRepo.CreateAsync(message);

            var msgRes = ToResponse(message);
            PushMessage(msgRes);
            return msgRes;


        }

        // private methods

        private static List<MessagesResponse> MapToResponse(List<Message> messages)
        {
            return messages.Select(m => new MessagesResponse
            {
                MessageId = m.Id,
                ConversationId = m.ConversationId,
                SenderId = m.SenderId,
                Content = m.Content,
                SentAt = m.SentAt,
                EditedAt = m.EditedAt,
                DeletedAt = m.DeletedAt
            }).ToList();
        }

        private MessagesResponse ToResponse(Message message) => new MessagesResponse()
        {
            MessageId = message.Id,
            ConversationId = message.ConversationId,
            SenderId = message.SenderId,
            Content = message.Content,
            SentAt = message.SentAt,
        };

        private async void PushMessage(MessagesResponse response)
        {
            try
            {
                var other = await _unitOfWork.ConversationRepo.GetOtherParticipantAsync(response.ConversationId, response.SenderId);
                if (other is null) return;

                await _notifier.NotifyMessageAsync(other.UserId, response);
            }
            catch (Exception ex)
            {
                // message DB mein save ho chuka, push fail se send fail nahi hona chahiye
                Console.WriteLine($"Push failed: {ex.Message}");
            }
        }

    }
}
