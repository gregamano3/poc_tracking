using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for Driver creation
    /// </summary>
    public class CreateDriverDto
    {
        /// <summary>
        /// User ID (linked to Clerk user)
        /// </summary>
        [Required(ErrorMessage = "UserId is required")]
        public Guid UserId { get; set; }

        /// <summary>
        /// Driver's license number
        /// </summary>
        [Required(ErrorMessage = "LicenseNumber is required")]
        [StringLength(50, ErrorMessage = "LicenseNumber cannot exceed 50 characters")]
        public string LicenseNumber { get; set; } = string.Empty;

        /// <summary>
        /// Driver's phone number
        /// </summary>
        [Required(ErrorMessage = "PhoneNumber is required")]
        [StringLength(20, ErrorMessage = "PhoneNumber cannot exceed 20 characters")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string PhoneNumber { get; set; } = string.Empty;
    }

    /// <summary>
    /// Data Transfer Object for Driver updates
    /// </summary>
    public class UpdateDriverDto
    {
        /// <summary>
        /// Driver's license number
        /// </summary>
        [Required(ErrorMessage = "LicenseNumber is required")]
        [StringLength(50, ErrorMessage = "LicenseNumber cannot exceed 50 characters")]
        public string LicenseNumber { get; set; } = string.Empty;

        /// <summary>
        /// Driver's phone number
        /// </summary>
        [Required(ErrorMessage = "PhoneNumber is required")]
        [StringLength(20, ErrorMessage = "PhoneNumber cannot exceed 20 characters")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string PhoneNumber { get; set; } = string.Empty;
    }

    /// <summary>
    /// Data Transfer Object for Driver response
    /// </summary>
    public class DriverDto
    {
        /// <summary>
        /// Driver unique identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// User ID (linked to Clerk user)
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// User information
        /// </summary>
        public UserDto? User { get; set; }

        /// <summary>
        /// Driver's license number
        /// </summary>
        public string LicenseNumber { get; set; } = string.Empty;

        /// <summary>
        /// Driver's phone number
        /// </summary>
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User who created this driver
        /// </summary>
        public Guid? CreatedBy { get; set; }

        /// <summary>
        /// User who last updated this driver
        /// </summary>
        public Guid? UpdatedBy { get; set; }
    }
}
