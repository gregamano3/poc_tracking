using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service interface for tenant operations
    /// </summary>
    public interface ITenantService : IService
    {
        /// <summary>
        /// Creates a new tenant
        /// </summary>
        /// <param name="name">The tenant name</param>
        /// <param name="description">Optional description</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The created tenant</returns>
        Task<Tenant> CreateTenantAsync(string name, string? description = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a tenant by ID
        /// </summary>
        /// <param name="id">The tenant ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The tenant if found, null otherwise</returns>
        Task<Tenant?> GetTenantByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a tenant by name
        /// </summary>
        /// <param name="name">The tenant name</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The tenant if found, null otherwise</returns>
        Task<Tenant?> GetTenantByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all tenants
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of all tenants</returns>
        Task<IEnumerable<Tenant>> GetAllTenantsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates a tenant
        /// </summary>
        /// <param name="tenant">The tenant to update</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated tenant</returns>
        Task<Tenant> UpdateTenantAsync(Tenant tenant, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a tenant
        /// </summary>
        /// <param name="id">The tenant ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task DeleteTenantAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a tenant name is available
        /// </summary>
        /// <param name="name">The tenant name to check</param>
        /// <param name="excludeId">Optional ID to exclude from the check</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if the name is available, false otherwise</returns>
        Task<bool> IsTenantNameAvailableAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    }
}
