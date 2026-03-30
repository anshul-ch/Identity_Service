
using IdentityService.Domain.Entities;
using IdentityService.Domain.Enums;
using IdentityService.Domain.Interfaces;
using IdentityService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Repositories
{
    public class KycRepository : IKycRepository
    {
        private readonly IdentityDbContext _db;
        public KycRepository(IdentityDbContext db)
        {
            _db = db;
        }

        public Task<KycSubmission?> GetByIdAsync(Guid id) => _db.KycSubmissions.Include(k => k.User).FirstOrDefaultAsync(k => k.Id == id);

        public Task<KycSubmission?> GetLatestByUserIdAsync(Guid userId) =>
            _db.KycSubmissions.Where(k => k.UserId == userId).OrderByDescending(k => k.SubmittedAt).FirstOrDefaultAsync();

        public async Task<IEnumerable<KycSubmission>> GetByStatusAsync(KycStatus status) =>
            await _db.KycSubmissions.Include(k => k.User).Where(k => k.Status == status).OrderByDescending(k => k.SubmittedAt).ToListAsync();

        public async Task AddAsync(KycSubmission submission)
        {
            await _db.KycSubmissions.AddAsync(submission);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(KycSubmission submission)
        {
            _db.KycSubmissions.Update(submission);
            await _db.SaveChangesAsync();
        }
    }
}
