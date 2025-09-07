using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for User creation
    /// </summary>
    public class CreateUserDto
    {
        /// <summary>
        /// Clerk user ID
        /// </summary>
        [Required(ErrorMessage = "ClerkUserId is required")]
        [StringLength(100, ErrorMessage = "ClerkUserId cannot exceed 100 characters")]
        public string ClerkUserId { get; set; } = string.Empty;

        /// <summary>
        /// User's full name
        /// </summary>
        [Required(ErrorMessage = "FullName is required")]
        [StringLength(200, ErrorMessage = "FullName cannot exceed 200 characters")]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// User's email address
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Tenant ID (required for tenant isolation)
        /// </summary>
        [Required(ErrorMessage = "TenantId is required")]
        public Guid TenantId { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for User updates
    /// </summary>
    public class UpdateUserDto
    {
        /// <summary>
        /// User's full name
        /// </summary>
        [Required(ErrorMessage = "FullName is required")]
        [StringLength(200, ErrorMessage = "FullName cannot exceed 200 characters")]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// User's email address
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Tenant ID
        /// </summary>
        [Required(ErrorMessage = "TenantId is required")]
        public Guid TenantId { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for User response
    /// </summary>
    public class UserDto
    {
        /// <summary>
        /// User unique identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Clerk user ID
        /// </summary>
        public string ClerkUserId { get; set; } = string.Empty;

        /// <summary>
        /// User's full name
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// User's email address
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Tenant ID
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Tenant information
        /// </summary>
        public TenantDto? Tenant { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User who created this user
        /// </summary>
        public Guid? CreatedBy { get; set; }

        /// <summary>
        /// User who last updated this user
        /// </summary>
        public Guid? UpdatedBy { get; set; }
    }
}
