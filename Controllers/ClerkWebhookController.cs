using Microsoft.AspNetCore.Mvc;
using poc_tracking.Contracts.Services;
using poc_tracking.Models.Responses;
using System.Text.Json;

namespace poc_tracking.Controllers
{
    /// <summary>
    /// Controller for handling Clerk webhooks
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ClerkWebhookController : BaseController
    {
        private readonly IClerkService _clerkService;
        private readonly ILogger<ClerkWebhookController> _logger;

        public ClerkWebhookController(IClerkService clerkService, ILogger<ClerkWebhookController> logger)
        {
            _clerkService = clerkService;
            _logger = logger;
        }

        /// <summary>
        /// Handles Clerk user webhooks for user synchronization
        /// </summary>
        /// <returns>Success response</returns>
        [HttpPost("user")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        [ProducesResponseType(typeof(ApiResponse), 401)]
        [ProducesResponseType(typeof(ApiResponse), 500)]
        public async Task<IActionResult> HandleUserWebhook()
        {
            try
            {
                // Read the raw request body
                using var reader = new StreamReader(Request.Body);
                var payload = await reader.ReadToEndAsync();

                // Get the signature from headers
                var signature = Request.Headers["svix-signature"].FirstOrDefault();
                if (string.IsNullOrEmpty(signature))
                {
                    _logger.LogWarning("Missing svix-signature header in Clerk webhook");
                    return CreateResponse(400, "Missing signature header");
                }

                // Verify the webhook signature
                if (!_clerkService.VerifyWebhookSignature(payload, signature))
                {
                    _logger.LogWarning("Invalid webhook signature from Clerk");
                    return CreateResponse(401, "Invalid signature");
                }

                // Parse the webhook payload
                var webhookData = JsonSerializer.Deserialize<ClerkWebhookPayload>(payload);
                if (webhookData == null)
                {
                    _logger.LogWarning("Failed to parse Clerk webhook payload");
                    return CreateResponse(400, "Invalid payload");
                }

                // Handle different webhook types
                switch (webhookData.Type)
                {
                    case "user.created":
                    case "user.updated":
                        var userData = JsonSerializer.Deserialize<ClerkUserData>(webhookData.Data.ToString() ?? "{}");
                        if (userData != null) await HandleUserSync(userData);
                        break;
                    case "user.deleted":
                        var deletedUserData = JsonSerializer.Deserialize<ClerkUserData>(webhookData.Data.ToString() ?? "{}");
                        if (deletedUserData != null) await HandleUserDeletion(deletedUserData);
                        break;
                    case "organization.created":
                    case "organization.updated":
                        var orgData = JsonSerializer.Deserialize<ClerkOrganizationData>(webhookData.Data.ToString() ?? "{}");
                        if (orgData != null) await HandleOrganizationSync(orgData);
                        break;
                    case "organization.deleted":
                        var deletedOrgData = JsonSerializer.Deserialize<ClerkOrganizationData>(webhookData.Data.ToString() ?? "{}");
                        if (deletedOrgData != null) await HandleOrganizationDeletion(deletedOrgData);
                        break;
                    case "organizationMembership.created":
                    case "organizationMembership.updated":
                        var membershipData = JsonSerializer.Deserialize<ClerkOrganizationMembershipData>(webhookData.Data.ToString() ?? "{}");
                        if (membershipData != null) await HandleOrganizationMembershipSync(membershipData);
                        break;
                    case "organizationMembership.deleted":
                        var deletedMembershipData = JsonSerializer.Deserialize<ClerkOrganizationMembershipData>(webhookData.Data.ToString() ?? "{}");
                        if (deletedMembershipData != null) await HandleOrganizationMembershipDeletion(deletedMembershipData);
                        break;
                    default:
                        _logger.LogInformation("Unhandled webhook type: {Type}", webhookData.Type);
                        break;
                }

                return CreateResponse(200, "Webhook processed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Clerk webhook");
                return CreateResponse(500, $"An error occurred while processing the webhook: {ex.Message}");
            }
        }

        private async Task HandleUserSync(ClerkUserData userData)
        {
            try
            {
                var user = await _clerkService.SyncUserFromClerkAsync(
                    userData.Id,
                    userData.EmailAddresses.FirstOrDefault()?.EmailAddress ?? "",
                    $"{userData.FirstName} {userData.LastName}".Trim()
                );

                _logger.LogInformation("Synced user {UserId} from Clerk", user.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing user {ClerkUserId} from Clerk", userData.Id);
                throw;
            }
        }

        private async Task HandleUserDeletion(ClerkUserData userData)
        {
            try
            {
                // You might want to soft delete or mark the user as inactive
                // instead of hard deleting for audit purposes
                _logger.LogInformation("User {ClerkUserId} deleted from Clerk", userData.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling user deletion {ClerkUserId}", userData.Id);
                throw;
            }
        }

        private async Task HandleOrganizationSync(ClerkOrganizationData organizationData)
        {
            try
            {
                // For now, we'll handle organization creation through our API
                // This webhook can be used for updates if needed
                _logger.LogInformation("Organization {OrganizationId} synced from Clerk", organizationData.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing organization {OrganizationId} from Clerk", organizationData.Id);
                throw;
            }
        }

        private async Task HandleOrganizationDeletion(ClerkOrganizationData organizationData)
        {
            try
            {
                // Handle organization deletion
                _logger.LogInformation("Organization {OrganizationId} deleted from Clerk", organizationData.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling organization deletion {OrganizationId}", organizationData.Id);
                throw;
            }
        }

        private async Task HandleOrganizationMembershipSync(ClerkOrganizationMembershipData membershipData)
        {
            try
            {
                // Sync user's role in organization
                var user = await _clerkService.SyncUserFromClerkAsync(
                    membershipData.PublicUserData.Id,
                    membershipData.PublicUserData.EmailAddresses.FirstOrDefault()?.EmailAddress ?? "",
                    $"{membershipData.PublicUserData.FirstName} {membershipData.PublicUserData.LastName}".Trim(),
                    null, // We'll need to map organization ID to tenant ID
                    membershipData.Role
                );

                _logger.LogInformation("Organization membership synced for user {UserId} with role {Role}", user.Id, membershipData.Role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing organization membership for user {ClerkUserId}", membershipData.PublicUserData.Id);
                throw;
            }
        }

        private async Task HandleOrganizationMembershipDeletion(ClerkOrganizationMembershipData membershipData)
        {
            try
            {
                // Handle organization membership deletion
                _logger.LogInformation("Organization membership deleted for user {ClerkUserId}", membershipData.PublicUserData.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling organization membership deletion {ClerkUserId}", membershipData.PublicUserData.Id);
                throw;
            }
        }
    }

    /// <summary>
    /// Clerk webhook payload structure
    /// </summary>
    public class ClerkWebhookPayload
    {
        public string Type { get; set; } = string.Empty;
        public object Data { get; set; } = new();
    }

    /// <summary>
    /// Clerk user data structure
    /// </summary>
    public class ClerkUserData
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<ClerkEmailAddress> EmailAddresses { get; set; } = new();
    }

    /// <summary>
    /// Clerk email address structure
    /// </summary>
    public class ClerkEmailAddress
    {
        public string EmailAddress { get; set; } = string.Empty;
        public bool Verification { get; set; }
    }

    /// <summary>
    /// Clerk organization data structure
    /// </summary>
    public class ClerkOrganizationData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool HasImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// Clerk organization membership data structure
    /// </summary>
    public class ClerkOrganizationMembershipData
    {
        public string Id { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string OrganizationId { get; set; } = string.Empty;
        public string PublicUserId { get; set; } = string.Empty;
        public ClerkUserData PublicUserData { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
