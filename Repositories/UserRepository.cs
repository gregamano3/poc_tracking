using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Data;
using poc_tracking.Models;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Repository implementation for User entities
    /// </summary>
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByClerkUserIdAsync(string clerkUserId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.ClerkUserId == clerkUserId, cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        public async Task<IEnumerable<User>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Where(u => u.TenantId == tenantId).ToListAsync(cancellationToken);
        }

        public async Task<bool> IsEmailAvailableAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(u => u.Email == email);
            
            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }
    }
}
