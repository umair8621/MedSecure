using System.IdentityModel.Tokens.Jwt;

namespace MedSecureClient.Security
{
    public class JwtParser
    {
        public static string? GetRole(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            return jwt.Claims
            .FirstOrDefault(c => c.Type == "role" || c.Type.EndsWith("/role"))
            ?.Value;
        }

        public static string? GetUsername(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            return jwt.Claims
                .FirstOrDefault(c => c.Type.EndsWith("/name"))
                ?.Value;
        }
    }
}
