using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Models.DTOs;
using poc_tracking.Models.Responses;
using poc_tracking.Models;
using poc_tracking.Contracts.Services;
using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for managing tenants (organizations)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TenantsController : BaseController
    {
        private readonly ITenantService _tenantService;

        public TenantsController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        /// <summary>
        /// Gets all tenants
        /// </summary>
        /// <returns>List of all tenants</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<TenantDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetTenants()
        {
            try
            {
                var tenants = await _tenantService.GetAllTenantsAsync();
                var tenantDtos = tenants.Select(t => new TenantDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    CreatedBy = t.CreatedBy,
                    UpdatedBy = t.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Tenants retrieved successfully", tenantDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving tenants: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a specific tenant by ID
        /// </summary>
        /// <param name="id">Tenant ID</param>
        /// <returns>Tenant details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TenantDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetTenant(Guid id)
        {
            try
            {
                var tenant = await _tenantService.GetTenantByIdAsync(id);

                if (tenant == null)
                {
                    return CreateResponse(404, "Tenant not found");
                }

                var tenantDto = new TenantDto
                {
                    Id = tenant.Id,
                    Name = tenant.Name,
                    Description = tenant.Description,
                    CreatedAt = tenant.CreatedAt,
                    UpdatedAt = tenant.UpdatedAt,
                    CreatedBy = tenant.CreatedBy,
                    UpdatedBy = tenant.UpdatedBy
                };

                return CreateResponse(200, "Tenant retrieved successfully", tenantDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving tenant: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a new tenant
        /// </summary>
        /// <param name="createTenantDto">Tenant creation data</param>
        /// <returns>Created tenant</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TenantDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CreateTenant([FromBody] CreateTenantDto createTenantDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return CreateResponse(400, "Validation failed", errors: errors);
                }

                var tenant = await _tenantService.CreateTenantAsync(createTenantDto.Name, createTenantDto.Description);

                var tenantDto = new TenantDto
                {
                    Id = tenant.Id,
                    Name = tenant.Name,
                    Description = tenant.Description,
                    CreatedAt = tenant.CreatedAt,
                    UpdatedAt = tenant.UpdatedAt,
                    CreatedBy = tenant.CreatedBy,
                    UpdatedBy = tenant.UpdatedBy
                };

                return CreateResponse(201, "Tenant created successfully", tenantDto);
            }
            catch (InvalidOperationException ex)
            {
                return CreateResponse(400, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error creating tenant: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing tenant
        /// </summary>
        /// <param name="id">Tenant ID</param>
        /// <param name="updateTenantDto">Tenant update data</param>
        /// <returns>Updated tenant</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<TenantDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> UpdateTenant(Guid id, [FromBody] UpdateTenantDto updateTenantDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return CreateResponse(400, "Validation failed", errors: errors);
                }

                var tenant = await _tenantService.GetTenantByIdAsync(id);
                if (tenant == null)
                {
                    return CreateResponse(404, "Tenant not found");
                }

                tenant.Name = updateTenantDto.Name;
                tenant.Description = updateTenantDto.Description;

                var updatedTenant = await _tenantService.UpdateTenantAsync(tenant);

                var tenantDto = new TenantDto
                {
                    Id = updatedTenant.Id,
                    Name = updatedTenant.Name,
                    Description = updatedTenant.Description,
                    CreatedAt = updatedTenant.CreatedAt,
                    UpdatedAt = updatedTenant.UpdatedAt,
                    CreatedBy = updatedTenant.CreatedBy,
                    UpdatedBy = updatedTenant.UpdatedBy
                };

                return CreateResponse(200, "Tenant updated successfully", tenantDto);
            }
            catch (InvalidOperationException ex)
            {
                return CreateResponse(400, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error updating tenant: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a tenant
        /// </summary>
        /// <param name="id">Tenant ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> DeleteTenant(Guid id)
        {
            try
            {
                var tenant = await _tenantService.GetTenantByIdAsync(id);
                if (tenant == null)
                {
                    return CreateResponse(404, "Tenant not found");
                }

                await _tenantService.DeleteTenantAsync(id);

                return CreateResponse(200, "Tenant deleted successfully");
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error deleting tenant: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if a tenant name is available
        /// </summary>
        /// <param name="name">Tenant name to check</param>
        /// <param name="excludeId">Optional tenant ID to exclude from check</param>
        /// <returns>Availability status</returns>
        [HttpGet("check-name-availability")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CheckNameAvailability([FromQuery] string name, [FromQuery] Guid? excludeId = null)
        {
            try
            {
                var isAvailable = await _tenantService.IsTenantNameAvailableAsync(name, excludeId);

                var result = new { IsAvailable = isAvailable, Name = name };
                return CreateResponse(200, isAvailable ? "Name is available" : "Name is not available", result);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error checking name availability: {ex.Message}");
            }
        }
    }
}
