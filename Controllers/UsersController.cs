using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using poc_tracking.Models.DTOs;
using poc_tracking.Models.Responses;
using poc_tracking.Models;
using poc_tracking.Contracts.Services;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for managing users
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : BaseController
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <returns>List of all users</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<UserDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                var userDtos = users.Select(u => new UserDto
                {
                    Id = u.Id,
                    ClerkUserId = u.ClerkUserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    TenantId = u.TenantId,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    CreatedBy = u.CreatedBy,
                    UpdatedBy = u.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Users retrieved successfully", userDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving users: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a specific user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetUser(Guid id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);

                if (user == null)
                {
                    return CreateResponse(404, "User not found");
                }

                var userDto = new UserDto
                {
                    Id = user.Id,
                    ClerkUserId = user.ClerkUserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    TenantId = user.TenantId,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                    CreatedBy = user.CreatedBy,
                    UpdatedBy = user.UpdatedBy
                };

                return CreateResponse(200, "User retrieved successfully", userDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving user: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a user by Clerk user ID
        /// </summary>
        /// <param name="clerkUserId">Clerk user ID</param>
        /// <returns>User details</returns>
        [HttpGet("by-clerk/{clerkUserId}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetUserByClerkId(string clerkUserId)
        {
            try
            {
                var user = await _userService.GetUserByClerkIdAsync(clerkUserId);

                if (user == null)
                {
                    return CreateResponse(404, "User not found");
                }

                var userDto = new UserDto
                {
                    Id = user.Id,
                    ClerkUserId = user.ClerkUserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    TenantId = user.TenantId,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                    CreatedBy = user.CreatedBy,
                    UpdatedBy = user.UpdatedBy
                };

                return CreateResponse(200, "User retrieved successfully", userDto);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving user: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets users by tenant ID
        /// </summary>
        /// <param name="tenantId">Tenant ID</param>
        /// <returns>List of users belonging to the tenant</returns>
        [HttpGet("by-tenant/{tenantId}")]
        [ProducesResponseType(typeof(ApiResponse<List<UserDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> GetUsersByTenant(Guid tenantId)
        {
            try
            {
                var users = await _userService.GetUsersByTenantAsync(tenantId);
                var userDtos = users.Select(u => new UserDto
                {
                    Id = u.Id,
                    ClerkUserId = u.ClerkUserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    TenantId = u.TenantId,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    CreatedBy = u.CreatedBy,
                    UpdatedBy = u.UpdatedBy
                }).ToList();

                return CreateResponse(200, "Users retrieved successfully", userDtos);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error retrieving users: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto createUserDto)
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

                var user = await _userService.CreateUserAsync(
                    createUserDto.ClerkUserId, 
                    createUserDto.FullName, 
                    createUserDto.Email, 
                    createUserDto.TenantId);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    ClerkUserId = user.ClerkUserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    TenantId = user.TenantId,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                    CreatedBy = user.CreatedBy,
                    UpdatedBy = user.UpdatedBy
                };

                return CreateResponse(201, "User created successfully", userDto);
            }
            catch (InvalidOperationException ex)
            {
                return CreateResponse(400, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error creating user: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="updateUserDto">User update data</param>
        /// <returns>Updated user</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDto updateUserDto)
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

                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                {
                    return CreateResponse(404, "User not found");
                }

                user.FullName = updateUserDto.FullName;
                user.Email = updateUserDto.Email;
                user.TenantId = updateUserDto.TenantId;

                var updatedUser = await _userService.UpdateUserAsync(user);

                var userDto = new UserDto
                {
                    Id = updatedUser.Id,
                    ClerkUserId = updatedUser.ClerkUserId,
                    FullName = updatedUser.FullName,
                    Email = updatedUser.Email,
                    TenantId = updatedUser.TenantId,
                    CreatedAt = updatedUser.CreatedAt,
                    UpdatedAt = updatedUser.UpdatedAt,
                    CreatedBy = updatedUser.CreatedBy,
                    UpdatedBy = updatedUser.UpdatedBy
                };

                return CreateResponse(200, "User updated successfully", userDto);
            }
            catch (InvalidOperationException ex)
            {
                return CreateResponse(400, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error updating user: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 404)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                {
                    return CreateResponse(404, "User not found");
                }

                await _userService.DeleteUserAsync(id);

                return CreateResponse(200, "User deleted successfully");
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error deleting user: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if an email is available
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <param name="excludeId">Optional user ID to exclude from check</param>
        /// <returns>Availability status</returns>
        [HttpGet("check-email-availability")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> CheckEmailAvailability([FromQuery] string email, [FromQuery] Guid? excludeId = null)
        {
            try
            {
                var isAvailable = await _userService.IsEmailAvailableAsync(email, excludeId);

                var result = new { IsAvailable = isAvailable, Email = email };
                return CreateResponse(200, isAvailable ? "Email is available" : "Email is not available", result);
            }
            catch (Exception ex)
            {
                return CreateResponse(500, $"Error checking email availability: {ex.Message}");
            }
        }
    }
}
