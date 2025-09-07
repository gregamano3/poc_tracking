using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Contracts.Services;
using poc_tracking.Models.DTOs;
using poc_tracking.Models.Responses;
using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for managing organizations (tenants)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrganizationsController : BaseController
    {
        private readonly IClerkService _clerkService;
        private readonly ITenantService _tenantService;

        public OrganizationsController(IClerkService clerkService, ITenantService tenantService)
        {
            _clerkService = clerkService;
            _tenantService = tenantService;
        }

        /// <summary>
        /// Creates a new organization and assigns the current user as owner
        /// </summary>
        /// <param name="createOrganizationDto">The organization creation data</param>
        /// <returns>The created organization</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<OrganizationDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CreateOrganization([FromBody] CreateOrganizationDto createOrganizationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return CreateResponse(400, "Invalid organization data");
                }

                var currentClerkUserId = _clerkService.GetCurrentClerkUserId();
                if (string.IsNullOrEmpty(currentClerkUserId))
                {
                    return CreateResponse(401, "User not authenticated");
                }

                var (tenant, user) = await _clerkService.CreateOrganizationAsync(
                    currentClerkUserId,
                    createOrganizationDto.Name,
                    createOrganizationDto.Description);

                var organizationDto = new OrganizationDto
                {
                    Id = tenant.Id,
                    Name = tenant.Name,
                    Description = tenant.Description,
                    CreatedAt = tenant.CreatedAt,
                    UpdatedAt = tenant.UpdatedAt,
                    UserRole = user.Role
                };

                return CreateResponse(201, "Organization created successfully", organizationDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while creating the organization: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the current user's organization
        /// </summary>
        /// <returns>The user's organization</returns>
        [HttpGet("my-organization")]
        [ProducesResponseType(typeof(ApiResponse<OrganizationDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetMyOrganization()
        {
            try
            {
                var currentUser = await _clerkService.GetCurrentUserAsync();
                if (currentUser == null)
                {
                    return CreateResponse(401, "User not authenticated");
                }

                if (currentUser.TenantId == Guid.Empty)
                {
                    return CreateResponse(404, "User is not associated with any organization");
                }

                var tenant = await _tenantService.GetTenantByIdAsync(currentUser.TenantId);
                if (tenant == null)
                {
                    return CreateResponse(404, "Organization not found");
                }

                var organizationDto = new OrganizationDto
                {
                    Id = tenant.Id,
                    Name = tenant.Name,
                    Description = tenant.Description,
                    CreatedAt = tenant.CreatedAt,
                    UpdatedAt = tenant.UpdatedAt,
                    UserRole = currentUser.Role
                };

                return CreateResponse(200, "Organization retrieved successfully", organizationDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"An error occurred while retrieving the organization: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Data Transfer Object for creating an organization
    /// </summary>
    public class CreateOrganizationDto
    {
        /// <summary>
        /// Organization name
        /// </summary>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description
        /// </summary>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for organization response
    /// </summary>
    public class OrganizationDto
    {
        /// <summary>
        /// Organization unique identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Organization name
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Current user's role in the organization
        /// </summary>
        public string UserRole { get; set; } = string.Empty;
    }
}
