using Microsoft.AspNetCore.Http;
using poc_tracking.Contracts.Services;

namespace poc_tracking.Services
{
    /// <summary>
    /// Implementation of tenant context service
    /// </summary>
    public class TenantContext : ITenantContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? GetCurrentTenantId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Items.TryGetValue("TenantId", out var tenantId) == true)
            {
                return tenantId as Guid?;
            }
            return null;
        }

        public Guid? GetCurrentUserId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Items.TryGetValue("UserId", out var userId) == true)
            {
                return userId as Guid?;
            }
            return null;
        }

        public string? GetCurrentUserRole()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Items.TryGetValue("UserRole", out var role) == true)
            {
                return role as string;
            }
            return null;
        }

        public bool HasRole(string role)
        {
            var currentRole = GetCurrentUserRole();
            return string.Equals(currentRole, role, StringComparison.OrdinalIgnoreCase);
        }

        public bool IsOwnerOrAdmin()
        {
            var currentRole = GetCurrentUserRole();
            return string.Equals(currentRole, "owner", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(currentRole, "admin", StringComparison.OrdinalIgnoreCase);
        }

        public Guid RequireTenantId()
        {
            var tenantId = GetCurrentTenantId();
            if (tenantId == null || tenantId == Guid.Empty)
            {
                throw new UnauthorizedAccessException("User must be associated with a tenant to access this resource");
            }
            return tenantId.Value;
        }
    }
}
