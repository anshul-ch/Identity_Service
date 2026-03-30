using IdentityService.Domain.Entities;
using IdentityService.Domain.Enums;

namespace IdentityService.Domain.Interfaces
{
    public interface IKycRepository
    {
        Task<KycSubmission?> GetByIdAsync(Guid id);
        Task<KycSubmission?> GetLatestByUserIdAsync(Guid userId);
        Task<IEnumerable<KycSubmission>> GetByStatusAsync(KycStatus status);
        Task AddAsync(KycSubmission submission);
        Task UpdateAsync(KycSubmission submission);
    }
}
