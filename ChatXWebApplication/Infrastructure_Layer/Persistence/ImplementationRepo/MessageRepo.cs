using Core_Layer.Entities;
using Core_Layer.InterfaceRepositories;
using Infrastructure_Layer.Data;
using Infrastructure_Layer.Persistence.ImplementationRepo.GenericRepo;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure_Layer.Persistence.ImplementationRepo
{
    public class MessageRepo : Repository<Message>, IMessageRepo
    {
        private readonly AppDbContext _context;
        public MessageRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Message>> GetAllMessagesByConversationIdAsync(Guid ConversationID)
        {
            return await _context.Messages.Where(m => m.ConversationId == ConversationID).OrderBy(m => m.SentAt).AsNoTracking().ToListAsync();
        }

        public async Task<List<Message>> GetMessagesByConversationIdAsync(Guid UserID,Guid ConversationID)
        {
            return await _context.Messages.Where(m => m.ConversationId == ConversationID && m.SenderId == UserID).OrderBy(m => m.SentAt).AsNoTracking().ToListAsync();
        }
    }
}