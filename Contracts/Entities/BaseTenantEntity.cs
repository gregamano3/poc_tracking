namespace poc_tracking.Contracts.Entities
{
    /// <summary>
    /// Base abstract class for tenant-specific entities
    /// </summary>
    public abstract class BaseTenantEntity : BaseAuditableEntity, ITenantEntity
    {
        public Guid TenantId { get; set; }
    }
}
