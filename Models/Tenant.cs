using System.ComponentModel.DataAnnotations;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Models
{
    public class Tenant : BaseAuditableEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty; // Company name
        
        [MaxLength(500)]
        public string? Description { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
