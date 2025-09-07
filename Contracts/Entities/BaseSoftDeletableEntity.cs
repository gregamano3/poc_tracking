namespace poc_tracking.Contracts.Entities
{
    /// <summary>
    /// Base abstract class for soft deletable entities
    /// </summary>
    public abstract class BaseSoftDeletableEntity : BaseAuditableEntity, ISoftDeletableEntity
    {
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public Guid? DeletedBy { get; set; }
    }
}
