namespace poc_tracking.Contracts.Entities
{
    /// <summary>
    /// Interface for entities that belong to a tenant (multi-tenant support)
    /// </summary>
    public interface ITenantEntity : IEntity
    {
        /// <summary>
        /// Tenant ID that owns this entity
        /// </summary>
        Guid TenantId { get; set; }
    }
}
