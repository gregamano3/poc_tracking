using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for Client creation
    /// </summary>
    public class CreateClientDto
    {
        /// <summary>
        /// User ID (linked to Clerk user)
        /// </summary>
        [Required(ErrorMessage = "UserId is required")]
        public Guid UserId { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Client response
    /// </summary>
    public class ClientDto
    {
        /// <summary>
        /// Client unique identifier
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
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User who created this client
        /// </summary>
        public Guid? CreatedBy { get; set; }

        /// <summary>
        /// User who last updated this client
        /// </summary>
        public Guid? UpdatedBy { get; set; }
    }
}
