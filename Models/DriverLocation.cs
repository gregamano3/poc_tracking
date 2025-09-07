using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    // Historical Logs
    public class DriverLocation : BaseEntity, ITenantEntity
    {
        [Required]
        public Guid DriverId { get; set; }
        public Driver Driver { get; set; } = null!;

        public Guid TenantId { get; set; } // Required for tenant isolation

        [Required]
        public double Latitude { get; set; }
        
        [Required]
        public double Longitude { get; set; }
        
        [Required]
        public DateTime Timestamp { get; set; }
    }
}
