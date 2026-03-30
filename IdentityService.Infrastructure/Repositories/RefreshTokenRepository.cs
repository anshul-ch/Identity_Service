using IdentityService.Domain.Entities;
using IdentityService.Domain.Interfaces;
using IdentityService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly IdentityDbContext _db;
        public RefreshTokenRepository(IdentityDbContext db) {
            _db = db;
        }

        public Task<RefreshToken?> GetByTokenAsync(string token) =>
            _db.RefreshTokens.Include(r => r.User).FirstOrDefaultAsync(r => r.Token == token && !r.IsRevoked);

        public async Task AddAsync(RefreshToken token)
        {
            await _db.RefreshTokens.AddAsync(token);
            await _db.SaveChangesAsync();
        }

        public async Task RevokeAsync(string token)
        {
            var existing = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);
            if (existing is null)
            {
                return;
            }
            existing.IsRevoked = true;
            await _db.SaveChangesAsync();
        }

        public async Task RevokeAllByUserAsync(Guid userId)
        {
            var tokens = await _db.RefreshTokens.Where(r => r.UserId == userId && !r.IsRevoked).ToListAsync();
            tokens.ForEach(t => t.IsRevoked = true);
            await _db.SaveChangesAsync();
        }
    }
}
