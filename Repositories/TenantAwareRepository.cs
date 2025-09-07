using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Data;
using System.Linq.Expressions;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Tenant-aware repository that automatically filters entities by tenant
    /// </summary>
    /// <typeparam name="TEntity">The entity type that implements ITenantEntity</typeparam>
    public class TenantAwareRepository<TEntity> : BaseRepository<TEntity> where TEntity : class, IEntity, ITenantEntity
    {
        private readonly ITenantContext _tenantContext;

        public TenantAwareRepository(ApplicationDbContext context, ITenantContext tenantContext) 
            : base(context)
        {
            _tenantContext = tenantContext;
        }

        public override async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantContext.RequireTenantId();
            return await _dbSet.FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, cancellationToken);
        }

        public override async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantContext.RequireTenantId();
            return await _dbSet.Where(e => e.TenantId == tenantId).ToListAsync(cancellationToken);
        }

        public override async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantContext.RequireTenantId();
            return await _dbSet.Where(e => e.TenantId == tenantId).Where(predicate).ToListAsync(cancellationToken);
        }

        public override async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantContext.RequireTenantId();
            return await _dbSet.Where(e => e.TenantId == tenantId).FirstOrDefaultAsync(predicate, cancellationToken);
        }

        public override async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantContext.RequireTenantId();
            return await _dbSet.Where(e => e.TenantId == tenantId).AnyAsync(predicate, cancellationToken);
        }

        public override async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantContext.RequireTenantId();
            return await _dbSet.Where(e => e.TenantId == tenantId).CountAsync(predicate, cancellationToken);
        }

        public override async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            // Ensure the entity has the correct tenant ID
            var tenantId = _tenantContext.RequireTenantId();
            entity.TenantId = tenantId;
            
            return await base.AddAsync(entity, cancellationToken);
        }

        public override async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            // Ensure all entities have the correct tenant ID
            var tenantId = _tenantContext.RequireTenantId();
            foreach (var entity in entities)
            {
                entity.TenantId = tenantId;
            }
            
            return await base.AddRangeAsync(entities, cancellationToken);
        }

        public override async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            // Verify the entity belongs to the current tenant
            var tenantId = _tenantContext.RequireTenantId();
            if (entity.TenantId != tenantId)
            {
                throw new UnauthorizedAccessException("Cannot update entity from different tenant");
            }
            
            return await base.UpdateAsync(entity, cancellationToken);
        }

        public override async Task RemoveByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var tenantId = _tenantContext.RequireTenantId();
            var entity = await _dbSet.FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, cancellationToken);
            
            if (entity == null)
            {
                throw new InvalidOperationException("Entity not found or does not belong to current tenant");
            }
            
            await base.RemoveByIdAsync(id, cancellationToken);
        }

        public override async Task RemoveAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            // Verify the entity belongs to the current tenant
            var tenantId = _tenantContext.RequireTenantId();
            if (entity.TenantId != tenantId)
            {
                throw new UnauthorizedAccessException("Cannot remove entity from different tenant");
            }
            
            await base.RemoveAsync(entity, cancellationToken);
        }

        /// <summary>
        /// Gets entities for a specific tenant (admin/owner only)
        /// </summary>
        /// <param name="tenantId">The tenant ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Entities for the specified tenant</returns>
        public async Task<IEnumerable<TEntity>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            // Only allow if user is owner or admin
            if (!_tenantContext.IsOwnerOrAdmin())
            {
                throw new UnauthorizedAccessException("Only owners and admins can access other tenant data");
            }
            
            return await _dbSet.Where(e => e.TenantId == tenantId).ToListAsync(cancellationToken);
        }
    }
}
