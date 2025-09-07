using poc_tracking.Models;

namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service interface for Clerk authentication and user management
    /// </summary>
    public interface IClerkService
    {
        /// <summary>
        /// Gets the current authenticated user from the HTTP context
        /// </summary>
        /// <returns>The authenticated user or null if not authenticated</returns>
        Task<User?> GetCurrentUserAsync();

        /// <summary>
        /// Gets the current user's Clerk ID from the JWT token
        /// </summary>
        /// <returns>The Clerk user ID or null if not authenticated</returns>
        string? GetCurrentClerkUserId();

        /// <summary>
        /// Gets the current user's tenant ID
        /// </summary>
        /// <returns>The tenant ID or null if not authenticated</returns>
        Guid? GetCurrentTenantId();

        /// <summary>
        /// Syncs a user from Clerk webhook data
        /// </summary>
        /// <param name="clerkUserId">The Clerk user ID</param>
        /// <param name="email">The user's email</param>
        /// <param name="fullName">The user's full name</param>
        /// <param name="tenantId">The tenant ID (optional)</param>
        /// <param name="role">The user's role (default: member)</param>
        /// <returns>The synced user</returns>
        Task<User> SyncUserFromClerkAsync(string clerkUserId, string email, string fullName, Guid? tenantId = null, string role = "member");

        /// <summary>
        /// Creates a new organization (tenant) and assigns the user as owner
        /// </summary>
        /// <param name="clerkUserId">The Clerk user ID</param>
        /// <param name="organizationName">The organization name</param>
        /// <param name="description">Optional description</param>
        /// <returns>The created tenant and user</returns>
        Task<(Tenant tenant, User user)> CreateOrganizationAsync(string clerkUserId, string organizationName, string? description = null);

        /// <summary>
        /// Verifies a Clerk webhook signature
        /// </summary>
        /// <param name="payload">The webhook payload</param>
        /// <param name="signature">The webhook signature</param>
        /// <returns>True if the signature is valid</returns>
        bool VerifyWebhookSignature(string payload, string signature);
    }
}
