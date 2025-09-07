using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for Order creation
    /// </summary>
    public class CreateOrderDto
    {
        /// <summary>
        /// Client ID
        /// </summary>
        [Required(ErrorMessage = "ClientId is required")]
        public Guid ClientId { get; set; }

        /// <summary>
        /// Pickup location ID
        /// </summary>
        [Required(ErrorMessage = "PickupLocationId is required")]
        public Guid PickupLocationId { get; set; }

        /// <summary>
        /// Dropoff location ID
        /// </summary>
        [Required(ErrorMessage = "DropoffLocationId is required")]
        public Guid DropoffLocationId { get; set; }

        /// <summary>
        /// When the order was requested
        /// </summary>
        [Required(ErrorMessage = "RequestedAt is required")]
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Data Transfer Object for Order updates
    /// </summary>
    public class UpdateOrderDto
    {
        /// <summary>
        /// Order status
        /// </summary>
        [Required(ErrorMessage = "Status is required")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters")]
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Driver ID (optional)
        /// </summary>
        public Guid? DriverId { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for assigning driver to order
    /// </summary>
    public class AssignDriverDto
    {
        /// <summary>
        /// Driver ID to assign
        /// </summary>
        [Required(ErrorMessage = "DriverId is required")]
        public Guid DriverId { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for updating order status
    /// </summary>
    public class UpdateOrderStatusDto
    {
        /// <summary>
        /// New order status
        /// </summary>
        [Required(ErrorMessage = "Status is required")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters")]
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Data Transfer Object for Order response
    /// </summary>
    public class OrderDto
    {
        /// <summary>
        /// Order unique identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Client ID
        /// </summary>
        public Guid ClientId { get; set; }

        /// <summary>
        /// Client information
        /// </summary>
        public ClientDto? Client { get; set; }

        /// <summary>
        /// Pickup location ID
        /// </summary>
        public Guid PickupLocationId { get; set; }

        /// <summary>
        /// Pickup location information
        /// </summary>
        public LocationDto? PickupLocation { get; set; }

        /// <summary>
        /// Dropoff location ID
        /// </summary>
        public Guid DropoffLocationId { get; set; }

        /// <summary>
        /// Dropoff location information
        /// </summary>
        public LocationDto? DropoffLocation { get; set; }

        /// <summary>
        /// When the order was requested
        /// </summary>
        public DateTime RequestedAt { get; set; }

        /// <summary>
        /// Order status
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Driver ID (optional)
        /// </summary>
        public Guid? DriverId { get; set; }

        /// <summary>
        /// Driver information
        /// </summary>
        public DriverDto? Driver { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User who created this order
        /// </summary>
        public Guid? CreatedBy { get; set; }

        /// <summary>
        /// User who last updated this order
        /// </summary>
        public Guid? UpdatedBy { get; set; }
    }
}
