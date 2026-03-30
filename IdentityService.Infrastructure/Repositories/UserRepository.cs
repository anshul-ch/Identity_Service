using IdentityService.Domain.Entities;
using IdentityService.Domain.Interfaces;
using IdentityService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IdentityDbContext _db;
        public UserRepository(IdentityDbContext db)
        {
            _db = db;
        }

        public Task<User?> GetByIdAsync(Guid id) => _db.Users.FirstOrDefaultAsync(u => u.Id == id);

        public Task<User?> GetByEmailAsync(string email) => _db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());

        public Task<bool> ExistsByEmailAsync(string email) => _db.Users.AnyAsync(u => u.Email == email.ToLower());

        public async Task<IEnumerable<User>> GetAllAsync(int page, int size) =>
            await _db.Users.OrderByDescending(u => u.CreatedAt).Skip((page - 1) * size).Take(size).ToListAsync();

        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
    }
}
