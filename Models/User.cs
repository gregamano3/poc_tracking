using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    public class User : BaseAuditableEntity, ITenantEntity
    {
        [Required]
        [MaxLength(100)]
        public string ClerkUserId { get; set; } = string.Empty; // From Clerk
        
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public Guid TenantId { get; set; } // Required for tenant isolation
        public Tenant? Tenant { get; set; }

        [MaxLength(50)]
        public string Role { get; set; } = "member"; // Default role: member, admin, owner

        public ICollection<Order> Orders { get; set; } = new List<Order>(); // If this user is a client
        public ICollection<Driver> Drivers { get; set; } = new List<Driver>(); // If this user manages drivers
    }
}
