using Core_Layer.Entities;
using Core_Layer.InterfaceRepositories;
using Infrastructure_Layer.Data;
using Infrastructure_Layer.Persistence.ImplementationRepo.GenericRepo;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure_Layer.Persistence.ImplementationRepo
{
    public class ConversationMemberRepo : Repository<ConversationMember>, IConversationMemberRepo
    {
        private readonly AppDbContext _context;
        public ConversationMemberRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ConversationMember> GetConversationMemberUserIdAsync(Guid UserID)
        {
            var Member = await _context.ConversationMembers.Where(c => c.UserId == UserID).FirstOrDefaultAsync();
            if (Member != null)
            {
                return Member;
            }
            return null!;
        }
    }
}
