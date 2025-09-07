namespace poc_tracking.Contracts.Services
{
    /// <summary>
    /// Service for accessing current tenant context
    /// </summary>
    public interface ITenantContext
    {
        /// <summary>
        /// Gets the current tenant ID
        /// </summary>
        /// <returns>The tenant ID or null if not available</returns>
        Guid? GetCurrentTenantId();

        /// <summary>
        /// Gets the current user ID
        /// </summary>
        /// <returns>The user ID or null if not available</returns>
        Guid? GetCurrentUserId();

        /// <summary>
        /// Gets the current user role
        /// </summary>
        /// <returns>The user role or null if not available</returns>
        string? GetCurrentUserRole();

        /// <summary>
        /// Checks if the current user has the specified role
        /// </summary>
        /// <param name="role">The role to check</param>
        /// <returns>True if the user has the role</returns>
        bool HasRole(string role);

        /// <summary>
        /// Checks if the current user is an owner or admin
        /// </summary>
        /// <returns>True if the user is owner or admin</returns>
        bool IsOwnerOrAdmin();

        /// <summary>
        /// Ensures the current user has a tenant
        /// </summary>
        /// <returns>The tenant ID</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown if no tenant is available</exception>
        Guid RequireTenantId();
    }
}
