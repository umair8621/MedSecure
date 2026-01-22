using Domain.DTOs.Auth;
using Domain.Interfaces;
using MedSecureApi.Data;
using MedSecureApi.Security;

namespace MedSecure.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext context;
        private readonly JwtTokenService jwt;

        public AuthService(AppDbContext context, JwtTokenService jwt)
        {
            this.context = context;
            this.jwt = jwt;
        }
        public LoginResponseDto Login(LoginRequestDto request)
        {
            
            var user = context.Users
                .FirstOrDefault(x => x.Username.ToLower() == request.Username.ToLower());

            
            if (user == null)
            {
                
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            
            bool isPasswordValid = PasswordHasher.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            var token = jwt.GenerateToken(user);

            return new LoginResponseDto
            {
                Username = user.Username,
                Role = user.Role.ToString(),
                Token = token
            };
        }
    }
}
