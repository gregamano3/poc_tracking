using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Models;

namespace poc_tracking.Services
{
    /// <summary>
    /// Service implementation for tenant operations
    /// </summary>
    public class TenantService : ITenantService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TenantService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Tenant> CreateTenantAsync(string name, string? description = null, CancellationToken cancellationToken = default)
        {
            var tenantRepository = _unitOfWork.Repository<Tenant>();

            // Check if name is available
            if (await tenantRepository.AnyAsync(t => t.Name == name, cancellationToken))
            {
                throw new InvalidOperationException("A tenant with this name already exists");
            }

            var tenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            await tenantRepository.AddAsync(tenant, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return tenant;
        }

        public async Task<Tenant?> GetTenantByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var tenantRepository = _unitOfWork.Repository<Tenant>();
            return await tenantRepository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<Tenant?> GetTenantByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var tenantRepository = _unitOfWork.Repository<Tenant>();
            return await tenantRepository.FirstOrDefaultAsync(t => t.Name == name, cancellationToken);
        }

        public async Task<IEnumerable<Tenant>> GetAllTenantsAsync(CancellationToken cancellationToken = default)
        {
            var tenantRepository = _unitOfWork.Repository<Tenant>();
            return await tenantRepository.GetAllAsync(cancellationToken);
        }

        public async Task<Tenant> UpdateTenantAsync(Tenant tenant, CancellationToken cancellationToken = default)
        {
            var tenantRepository = _unitOfWork.Repository<Tenant>();

            // Check if name is available (excluding current tenant)
            var existingTenant = await tenantRepository.FirstOrDefaultAsync(t => t.Name == tenant.Name && t.Id != tenant.Id, cancellationToken);
            if (existingTenant != null)
            {
                throw new InvalidOperationException("A tenant with this name already exists");
            }

            tenant.UpdatedAt = DateTime.UtcNow;
            await tenantRepository.UpdateAsync(tenant, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return tenant;
        }

        public async Task DeleteTenantAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var tenantRepository = _unitOfWork.Repository<Tenant>();
            await tenantRepository.RemoveByIdAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> IsTenantNameAvailableAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
        {
            var tenantRepository = _unitOfWork.Repository<Tenant>();
            
            var query = tenantRepository.FindAsync(t => t.Name == name, cancellationToken);
            var tenants = await query;
            
            if (excludeId.HasValue)
            {
                tenants = tenants.Where(t => t.Id != excludeId.Value);
            }

            return !tenants.Any();
        }
    }
}
