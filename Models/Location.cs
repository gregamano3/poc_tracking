using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    public class Location : BaseAuditableEntity, ITenantEntity
    {
        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        public Guid TenantId { get; set; } // Required for tenant isolation
        
        [Required]
        public double Latitude { get; set; }
        
        [Required]
        public double Longitude { get; set; }
    }
}
