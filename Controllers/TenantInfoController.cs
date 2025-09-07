using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Contracts.Services;
using poc_tracking.Models.Responses;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for tenant information and context
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TenantInfoController : BaseController
    {
        private readonly ITenantContext _tenantContext;
        private readonly IClerkService _clerkService;

        public TenantInfoController(ITenantContext tenantContext, IClerkService clerkService)
        {
            _tenantContext = tenantContext;
            _clerkService = clerkService;
        }

        /// <summary>
        /// Gets current tenant and user information
        /// </summary>
        /// <returns>Current tenant and user context</returns>
        [HttpGet("current")]
        [ProducesResponseType(typeof(ApiResponse<TenantInfoDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetCurrentTenantInfo()
        {
            try
            {
                var tenantId = _tenantContext.GetCurrentTenantId();
                var userId = _tenantContext.GetCurrentUserId();
                var userRole = _tenantContext.GetCurrentUserRole();
                var clerkUserId = _clerkService.GetCurrentClerkUserId();

                if (tenantId == null || userId == null)
                {
                    return CreateResponse(401, "User not associated with any tenant");
                }

                var currentUser = await _clerkService.GetCurrentUserAsync();
                if (currentUser?.Tenant == null)
                {
                    return CreateResponse(401, "Tenant information not found");
                }

                var tenantInfo = new TenantInfoDto
                {
                    TenantId = tenantId.Value,
                    TenantName = currentUser.Tenant.Name,
                    TenantDescription = currentUser.Tenant.Description,
                    UserId = userId.Value,
                    UserRole = userRole ?? "unknown",
                    ClerkUserId = clerkUserId ?? "unknown",
                    UserFullName = currentUser.FullName,
                    UserEmail = currentUser.Email,
                    IsOwnerOrAdmin = _tenantContext.IsOwnerOrAdmin()
                };

                return CreateResponse(200, "Tenant information retrieved successfully", tenantInfo);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while retrieving tenant information: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets tenant statistics (owner/admin only)
        /// </summary>
        /// <returns>Tenant statistics</returns>
        [HttpGet("stats")]
        [ProducesResponseType(typeof(ApiResponse<TenantStatsDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        [ProducesResponseType(typeof(ApiResponse), 403)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetTenantStats()
        {
            try
            {
                if (!_tenantContext.IsOwnerOrAdmin())
                {
                    return CreateResponse(403, "Only owners and admins can view tenant statistics");
                }

                var tenantId = _tenantContext.RequireTenantId();
                var currentUser = await _clerkService.GetCurrentUserAsync();
                
                if (currentUser?.Tenant == null)
                {
                    return CreateResponse(401, "Tenant information not found");
                }

                // Here you would typically get actual statistics from your services
                var stats = new TenantStatsDto
                {
                    TenantId = tenantId,
                    TenantName = currentUser.Tenant.Name,
                    TotalUsers = 1, // This would come from UserService
                    TotalDrivers = 0, // This would come from DriverService
                    TotalOrders = 0, // This would come from OrderService
                    ActiveOrders = 0,
                    CompletedOrders = 0
                };

                return CreateResponse(200, "Tenant statistics retrieved successfully", stats);
            }
            catch (UnauthorizedAccessException ex)
            {
                return CreateResponse(401, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while retrieving tenant statistics: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Data Transfer Object for tenant information
    /// </summary>
    public class TenantInfoDto
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string? TenantDescription { get; set; }
        public Guid UserId { get; set; }
        public string UserRole { get; set; } = string.Empty;
        public string ClerkUserId { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public bool IsOwnerOrAdmin { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for tenant statistics
    /// </summary>
    public class TenantStatsDto
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public int TotalUsers { get; set; }
        public int TotalDrivers { get; set; }
        public int TotalOrders { get; set; }
        public int ActiveOrders { get; set; }
        public int CompletedOrders { get; set; }
    }
}
