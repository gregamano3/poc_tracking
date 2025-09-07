namespace poc_tracking.Contracts.Entities
{
    /// <summary>
    /// Interface for entities that support auditing (creation and modification tracking)
    /// </summary>
    public interface IAuditableEntity : IEntity
    {
        /// <summary>
        /// Date and time when the entity was created
        /// </summary>
        DateTime CreatedAt { get; set; }

        /// <summary>
        /// Date and time when the entity was last modified
        /// </summary>
        DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// User ID who created the entity
        /// </summary>
        Guid? CreatedBy { get; set; }

        /// <summary>
        /// User ID who last modified the entity
        /// </summary>
        Guid? UpdatedBy { get; set; }
    }
}
