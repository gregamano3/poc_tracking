using Microsoft.AspNetCore.Http;
using poc_tracking.Contracts.Services;
using System.Security.Claims;

namespace poc_tracking.Middleware
{
    /// <summary>
    /// Middleware to extract and validate tenant information from authenticated user
    /// </summary>
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TenantMiddleware> _logger;

        public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IClerkService clerkService)
        {
            try
            {
                // Skip tenant validation for webhook endpoints and public endpoints
                if (ShouldSkipTenantValidation(context.Request.Path))
                {
                    await _next(context);
                    return;
                }

                // Check if user is authenticated
                if (context.User?.Identity?.IsAuthenticated == true)
                {
                    var currentUser = await clerkService.GetCurrentUserAsync();
                    
                    if (currentUser != null)
                    {
                        // Add tenant information to the current user claims
                        var tenantClaim = new Claim("tenant_id", currentUser.TenantId.ToString());
                        var roleClaim = new Claim("role", currentUser.Role);
                        
                        var identity = context.User.Identity as ClaimsIdentity;
                        identity?.AddClaim(tenantClaim);
                        identity?.AddClaim(roleClaim);

                        // Add tenant ID to HttpContext for easy access
                        context.Items["TenantId"] = currentUser.TenantId;
                        context.Items["UserRole"] = currentUser.Role;
                        context.Items["UserId"] = currentUser.Id;

                        _logger.LogDebug("User {UserId} authenticated for tenant {TenantId} with role {Role}", 
                            currentUser.Id, currentUser.TenantId, currentUser.Role);
                    }
                    else
                    {
                        _logger.LogWarning("Authenticated user not found in database");
                        context.Response.StatusCode = 401;
                        await context.Response.WriteAsync("User not found");
                        return;
                    }
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in TenantMiddleware");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Internal server error");
            }
        }

        private static bool ShouldSkipTenantValidation(PathString path)
        {
            var skipPaths = new[]
            {
                "/api/ClerkWebhook",
                "/swagger",
                "/health",
                "/api/Organizations" // Allow organization creation without tenant
            };

            return skipPaths.Any(skipPath => path.StartsWithSegments(skipPath));
        }
    }
}
