using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    public class Driver : BaseAuditableEntity, ITenantEntity
    {
        [Required]
        public Guid UserId { get; set; } // Clerk-linked user
        public User User { get; set; } = null!;

        public Guid TenantId { get; set; } // Required for tenant isolation

        [Required]
        [MaxLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<DriverLocation> Locations { get; set; } = new List<DriverLocation>();
    }
}
