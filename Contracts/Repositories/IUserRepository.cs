using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Repository interface for User entities
    /// </summary>
    public interface IUserRepository : IRepository<User>, IReadOnlyRepository<User>, ISpecificationRepository<User>
    {
        /// <summary>
        /// Gets a user by Clerk user ID
        /// </summary>
        /// <param name="clerkUserId">The Clerk user ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The user if found, null otherwise</returns>
        Task<User?> GetByClerkUserIdAsync(string clerkUserId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a user by email
        /// </summary>
        /// <param name="email">The user email</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The user if found, null otherwise</returns>
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets users by tenant ID
        /// </summary>
        /// <param name="tenantId">The tenant ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of users belonging to the tenant</returns>
        Task<IEnumerable<User>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if an email is available
        /// </summary>
        /// <param name="email">The email to check</param>
        /// <param name="excludeId">Optional ID to exclude from the check</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if the email is available, false otherwise</returns>
        Task<bool> IsEmailAvailableAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
    }
}
