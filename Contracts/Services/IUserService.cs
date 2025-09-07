using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Models;

namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service interface for user operations
    /// </summary>
    public interface IUserService : IService
    {
        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="clerkUserId">The Clerk user ID</param>
        /// <param name="fullName">The user's full name</param>
        /// <param name="email">The user's email</param>
        /// <param name="tenantId">Optional tenant ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The created user</returns>
        Task<User> CreateUserAsync(string clerkUserId, string fullName, string email, Guid? tenantId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        /// <param name="id">The user ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The user if found, null otherwise</returns>
        Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a user by Clerk user ID
        /// </summary>
        /// <param name="clerkUserId">The Clerk user ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The user if found, null otherwise</returns>
        Task<User?> GetUserByClerkIdAsync(string clerkUserId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a user by email
        /// </summary>
        /// <param name="email">The user email</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The user if found, null otherwise</returns>
        Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of all users</returns>
        Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets users by tenant ID
        /// </summary>
        /// <param name="tenantId">The tenant ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of users belonging to the tenant</returns>
        Task<IEnumerable<User>> GetUsersByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates a user
        /// </summary>
        /// <param name="user">The user to update</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The updated user</returns>
        Task<User> UpdateUserAsync(User user, CancellationToken cancellationToken = default);

        /// <summary>
        /// Assigns a user to a tenant
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="tenantId">The tenant ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task AssignUserToTenantAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a user from a tenant
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task RemoveUserFromTenantAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a user
        /// </summary>
        /// <param name="id">The user ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task DeleteUserAsync(Guid id, CancellationToken cancellationToken = default);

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
