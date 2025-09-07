using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    public class Order : BaseAuditableEntity, ITenantEntity
    {
        [Required]
        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public Guid TenantId { get; set; } // Required for tenant isolation

        [Required]
        public Guid PickupLocationId { get; set; }
        public Location PickupLocation { get; set; } = null!;

        [Required]
        public Guid DropoffLocationId { get; set; }
        public Location DropoffLocation { get; set; } = null!;

        [Required]
        public DateTime RequestedAt { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // Pending, Assigned, Completed, Cancelled

        public Guid? DriverId { get; set; } // Nullable until assigned
        public Driver? Driver { get; set; }
    }
}
