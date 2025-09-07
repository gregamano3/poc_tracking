using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Repository interface for Tenant entities
    /// </summary>
    public interface ITenantRepository : IRepository<Tenant>, IReadOnlyRepository<Tenant>, ISpecificationRepository<Tenant>
    {
        /// <summary>
        /// Gets a tenant by name
        /// </summary>
        /// <param name="name">The tenant name</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The tenant if found, null otherwise</returns>
        Task<Tenant?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a tenant name is available
        /// </summary>
        /// <param name="name">The tenant name to check</param>
        /// <param name="excludeId">Optional ID to exclude from the check</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if the name is available, false otherwise</returns>
        Task<bool> IsNameAvailableAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    }
}
