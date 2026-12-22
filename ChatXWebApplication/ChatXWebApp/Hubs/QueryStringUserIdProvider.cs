using Microsoft.AspNetCore.SignalR;

namespace ChatXWebApp.Hubs
{
    // SIRF LOCAL DEV: user ki id URL ke ?userId= se leta hai
    public class QueryStringUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            return connection.GetHttpContext()?.Request.Query["userId"].ToString();
        }
    }
}