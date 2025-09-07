using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    public class Client : BaseAuditableEntity, ITenantEntity
    {
        [Required]
        public Guid UserId { get; set; } // Linked to Clerk User
        public User User { get; set; } = null!;

        public Guid TenantId { get; set; } // Required for tenant isolation

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
