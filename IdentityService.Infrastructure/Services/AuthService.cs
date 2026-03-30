using DigitalWallet.Shared.Auth;
using IdentityService.Domain.Entities;
using IdentityService.Domain.Interfaces;

namespace IdentityService.Infrastructure.Services
{
    public class AuthService
    {
        private readonly IUserRepository _users;
        private readonly IRefreshTokenRepository _tokens;
        private readonly TokenService _tokenService;
        private readonly JwtSettings _jwtSettings;

        public AuthService(IUserRepository users, IRefreshTokenRepository tokens, TokenService tokenService, JwtSettings jwtSettings)
        {
            _users = users;
            _tokens = tokens;
            _tokenService = tokenService;
            _jwtSettings = jwtSettings;
        }

        public async Task<(string AccessToken, string RefreshToken)> LoginAsync(string email, string password)
        {
            var user = await _users.GetByEmailAsync(email) ?? throw new UnauthorizedAccessException("Invalid email or password.");

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException("Account is deactivated.");
            }

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            return await IssueTokensAsync(user);
        }

        public async Task<(string AccessToken, string RefreshToken)> RefreshAsync(string refreshToken)
        {
            var existing = await _tokens.GetByTokenAsync(refreshToken) ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            if (existing.ExpiresAt < DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Refresh token expired.");
            }

            await _tokens.RevokeAsync(refreshToken);
            return await IssueTokensAsync(existing.User);
        }

        public async Task LogoutAsync(string refreshToken)
        {
            await _tokens.RevokeAsync(refreshToken);
        }
        private async Task<(string, string)> IssueTokensAsync(User user)
        {
            var access = _tokenService.GenerateAccessToken(user.Id, user.Email, user.Role.ToString());
            var refresh = _tokenService.GenerateRefreshToken();

            await _tokens.AddAsync(new RefreshToken
            {
                UserId = user.Id,
                Token = refresh,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
            });

            return (access, refresh);
        }
    }
}
