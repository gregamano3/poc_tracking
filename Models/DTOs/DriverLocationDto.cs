using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for updating driver current location
    /// </summary>
    public class UpdateDriverLocationDto
    {
        /// <summary>
        /// Driver ID
        /// </summary>
        [Required(ErrorMessage = "DriverId is required")]
        public Guid DriverId { get; set; }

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
    /// Data Transfer Object for Driver current location response
    /// </summary>
    public class DriverCurrentLocationDto
    {
        /// <summary>
        /// Driver ID
        /// </summary>
        public Guid DriverId { get; set; }

        /// <summary>
        /// Driver information
        /// </summary>
        public DriverDto? Driver { get; set; }

        /// <summary>
        /// Latitude coordinate
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Driver location history response
    /// </summary>
    public class DriverLocationDto
    {
        /// <summary>
        /// Location unique identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Driver ID
        /// </summary>
        public Guid DriverId { get; set; }

        /// <summary>
        /// Driver information
        /// </summary>
        public DriverDto? Driver { get; set; }

        /// <summary>
        /// Latitude coordinate
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude coordinate
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Location timestamp
        /// </summary>
        public DateTime Timestamp { get; set; }
    }
}
