using BlazorClient.Services.Base;

namespace BlazorClient.Services
{
    public class AuthService : IAuthService
    {
        private readonly IClient _client;

        public AuthService(IClient client)
        {
            _client = client;
        }
    }
}
