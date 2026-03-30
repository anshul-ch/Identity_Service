using IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Data
{
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<KycSubmission> KycSubmissions => Set<KycSubmission>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                e.HasIndex(u => u.Email).IsUnique();
                e.Property(u => u.Email).HasMaxLength(256).IsRequired();
                e.Property(u => u.FullName).HasMaxLength(200).IsRequired();
                e.Property(u => u.PhoneNumber).HasMaxLength(20);
                e.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
                e.Property(u => u.Role).HasConversion<string>();
            });

            modelBuilder.Entity<KycSubmission>(e =>
            {
                e.HasKey(k => k.Id);
                e.Property(k => k.DocumentType).HasMaxLength(50).IsRequired();
                e.Property(k => k.DocumentUrl).HasMaxLength(1000).IsRequired();
                e.Property(k => k.Status).HasConversion<string>();
                e.Property(k => k.RejectionReason).HasMaxLength(500);
                e.HasOne(k => k.User)
                 .WithMany(u => u.KycSubmissions)
                 .HasForeignKey(k => k.UserId);
            });

            modelBuilder.Entity<RefreshToken>(e =>
            {
                e.HasKey(r => r.Id);
                e.HasIndex(r => r.Token).IsUnique();
                e.Property(r => r.Token).HasMaxLength(512).IsRequired();
                e.HasOne(r => r.User)
                 .WithMany(u => u.RefreshTokens)
                 .HasForeignKey(r => r.UserId);
            });
        }
    }
}
