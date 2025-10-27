using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorClient.Providers
{
    public class ApiAuthStateProvider : AuthenticationStateProvider
    {
        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            throw new NotImplementedException();
        }
    }
}
