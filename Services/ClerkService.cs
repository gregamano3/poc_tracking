using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Contracts.Services;
using poc_tracking.Models;
using poc_tracking.Models.Configuration;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace poc_tracking.Services
{
    /// <summary>
    /// Service implementation for Clerk authentication and user management
    /// </summary>
    public class ClerkService : IClerkService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private readonly ITenantRepository _tenantRepository;
        private readonly ClerkConfiguration _clerkConfig;

        public ClerkService(
            IHttpContextAccessor httpContextAccessor,
            IUserRepository userRepository,
            ITenantRepository tenantRepository,
            IOptions<ClerkConfiguration> clerkConfig)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _tenantRepository = tenantRepository;
            _clerkConfig = clerkConfig.Value;
        }

        public async Task<User?> GetCurrentUserAsync()
        {
            var clerkUserId = GetCurrentClerkUserId();
            if (string.IsNullOrEmpty(clerkUserId))
                return null;

            return await _userRepository.GetByClerkUserIdAsync(clerkUserId);
        }

        public string? GetCurrentClerkUserId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.User?.Identity?.IsAuthenticated != true)
                return null;

            return httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                   httpContext.User.FindFirst("sub")?.Value;
        }

        public Guid? GetCurrentTenantId()
        {
            var user = GetCurrentUserAsync().Result;
            return user?.TenantId;
        }

        public async Task<User> SyncUserFromClerkAsync(string clerkUserId, string email, string fullName, Guid? tenantId = null, string role = "member")
        {
            // Check if user already exists
            var existingUser = await _userRepository.GetByClerkUserIdAsync(clerkUserId);
            if (existingUser != null)
            {
                // Update existing user
                existingUser.Email = email;
                existingUser.FullName = fullName;
                if (tenantId.HasValue)
                {
                    existingUser.TenantId = tenantId.Value;
                }
                existingUser.Role = role;
                existingUser.UpdatedAt = DateTime.UtcNow;
                
                await _userRepository.UpdateAsync(existingUser);
                return existingUser;
            }

            // Create new user
            var newUser = new User
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Email = email,
                FullName = fullName,
                TenantId = tenantId ?? Guid.Empty, // Default tenant or require tenant selection
                Role = role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(newUser);
            return newUser;
        }

        /// <summary>
        /// Creates a new organization (tenant) and assigns the user as owner
        /// </summary>
        /// <param name="clerkUserId">The Clerk user ID</param>
        /// <param name="organizationName">The organization name</param>
        /// <param name="description">Optional description</param>
        /// <returns>The created tenant and user</returns>
        public async Task<(Tenant tenant, User user)> CreateOrganizationAsync(string clerkUserId, string organizationName, string? description = null)
        {
            // Create the tenant/organization
            var tenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = organizationName,
                Description = description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _tenantRepository.AddAsync(tenant);

            // Get or create the user and assign them as owner
            var user = await _userRepository.GetByClerkUserIdAsync(clerkUserId);
            if (user == null)
            {
                // This shouldn't happen if user sync is working properly
                throw new InvalidOperationException("User not found. Please ensure user is synchronized first.");
            }

            // Update user to be owner of the new organization
            user.TenantId = tenant.Id;
            user.Role = "owner";
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return (tenant, user);
        }

        public bool VerifyWebhookSignature(string payload, string signature)
        {
            if (string.IsNullOrEmpty(_clerkConfig.WebhookSecret))
                return false;

            try
            {
                var expectedSignature = ComputeSignature(payload, _clerkConfig.WebhookSecret);
                return string.Equals(signature, expectedSignature, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static string ComputeSignature(string payload, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
