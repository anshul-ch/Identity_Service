using IdentityService.Domain.Enums;

namespace IdentityService.Domain.Entities
{
    public class KycSubmission
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string DocumentType { get; set; } = string.Empty;   // Aadhaar / PAN / Passport
        public string DocumentUrl { get; set; } = string.Empty;
        public KycStatus Status { get; set; } = KycStatus.Pending;
        public Guid? ReviewedByAdminId { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}
