using MedSecure.BlazorUI.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MedSecureClient.Security
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly TokenService _tokenService;

        public CustomAuthStateProvider(TokenService tokenService)
        {
            _tokenService = tokenService;
        }


        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await _tokenService.GetTokenAsync();

                if (string.IsNullOrWhiteSpace(token))
                {
                    return AnonymousState();
                }

                var claims = GetClaimsFromToken(token);
                
                if (!claims.Any())
                {
                    return AnonymousState();
                }

                var identity = new ClaimsIdentity(claims, "jwt");
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Auth state error: {ex.Message}");
                return AnonymousState();
            }
        }

        private static AuthenticationState AnonymousState()
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        private IEnumerable<Claim> GetClaimsFromToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                return jwt.Claims;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Token Parsing Error: {ex.Message}");
                return new List<Claim>();
            }
        }


        public void NotifyUserAuthentication(string token)
        {
            var identity = new ClaimsIdentity(
                GetClaimsFromToken(token),
                "jwt"
            );

            var user = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(user))
            );
        }



        public async Task NotifyUserLogout()
        {
            await _tokenService.RemoveTokenAsync();
            
            NotifyAuthenticationStateChanged(
                Task.FromResult(AnonymousState())
            );
        }
    }
}


////Blazor ko by default pata hi nahi hota ke user logged-in hai ya nahi.
////AuthenticationStateProvider usko batata hai: