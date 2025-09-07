using System.ComponentModel.DataAnnotations;

namespace poc_tracking.Models.DTOs
{
    /// <summary>
    /// Data Transfer Object for Tenant creation
    /// </summary>
    public class CreateTenantDto
    {
        /// <summary>
        /// Tenant name (company name)
        /// </summary>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description
        /// </summary>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Tenant updates
    /// </summary>
    public class UpdateTenantDto
    {
        /// <summary>
        /// Tenant name (company name)
        /// </summary>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description
        /// </summary>
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Tenant response
    /// </summary>
    public class TenantDto
    {
        /// <summary>
        /// Tenant unique identifier
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Tenant name (company name)
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User who created the tenant
        /// </summary>
        public Guid? CreatedBy { get; set; }

        /// <summary>
        /// User who last updated the tenant
        /// </summary>
        public Guid? UpdatedBy { get; set; }
    }
}
