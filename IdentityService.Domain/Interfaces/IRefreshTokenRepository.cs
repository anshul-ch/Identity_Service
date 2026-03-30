using IdentityService.Domain.Entities;

namespace IdentityService.Domain.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task AddAsync(RefreshToken token);
        Task RevokeAsync(string token);
        Task RevokeAllByUserAsync(Guid userId);
    }
}
