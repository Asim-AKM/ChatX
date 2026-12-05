using Core_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core_Layer.InterfaceRepositories
{
    public interface IConversationMemberRepo
    {
        public Task<ConversationMember> GetConversationMemberUserIdAsync(Guid UserID);
    }
}
