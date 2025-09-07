using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for Location creation
    /// </summary>
    public class CreateLocationDto
    {
        /// <summary>
        /// Location address
        /// </summary>
        [Required(ErrorMessage = "Address is required")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Latitude coordinate
        /// </summary>
        [Required(ErrorMessage = "Latitude is required")]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate
        /// </summary>
        [Required(ErrorMessage = "Longitude is required")]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        public double Longitude { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Location updates
    /// </summary>
    public class UpdateLocationDto
    {
        /// <summary>
        /// Location address
        /// </summary>
        [Required(ErrorMessage = "Address is required")]
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Latitude coordinate
        /// </summary>
        [Required(ErrorMessage = "Latitude is required")]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate
        /// </summary>
        [Required(ErrorMessage = "Longitude is required")]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        public double Longitude { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Location response
    /// </summary>
    public class LocationDto
    {
        /// <summary>
        /// Location unique identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Location address
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Latitude coordinate
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User who created this location
        /// </summary>
        public Guid? CreatedBy { get; set; }

        /// <summary>
        /// User who last updated this location
        /// </summary>
        public Guid? UpdatedBy { get; set; }
    }
}
