using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Data;
using poc_tracking.Models;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Repository implementation for Tenant entities
    /// </summary>
    public class TenantRepository : BaseRepository<Tenant>, ITenantRepository
    {
        public TenantRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Tenant?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(t => t.Name == name, cancellationToken);
        }

        public async Task<bool> IsNameAvailableAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.Where(t => t.Name == name);
            
            if (excludeId.HasValue)
            {
                query = query.Where(t => t.Id != excludeId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }
    }
}
