using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    // Current/Latest Position
    public class DriverCurrentLocation : IEntity
    {
        [Required]
        public Guid DriverId { get; set; }
        public Driver Driver { get; set; } = null!;

        [Required]
        public double Latitude { get; set; }
        
        [Required]
        public double Longitude { get; set; }
        
        [Required]
        public DateTime LastUpdated { get; set; }

        // IEntity implementation
        public Guid Id 
        { 
            get => DriverId; 
            set => DriverId = value; 
        }
    }
}
