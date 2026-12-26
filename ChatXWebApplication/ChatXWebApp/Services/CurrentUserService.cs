using ChatXWebApp.Extentions;
using Microsoft.AspNetCore.Components.Authorization;

namespace ChatXWebApp.Services
{
    public class CurrentUserService(AuthenticationStateProvider auth) 
    {
        private readonly AuthenticationStateProvider _auth = auth;

        public async Task<Guid> GetUserIdAsync()
        {
            var state = await _auth.GetAuthenticationStateAsync();
            return state.User.GetUserId();
        }
    }
}

