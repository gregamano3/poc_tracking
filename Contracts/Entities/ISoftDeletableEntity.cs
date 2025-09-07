namespace poc_tracking.Contracts.Entities
{
    /// <summary>
    /// Interface for entities that support soft deletion
    /// </summary>
    public interface ISoftDeletableEntity : IEntity
    {
        /// <summary>
        /// Indicates whether the entity is soft deleted
        /// </summary>
        bool IsDeleted { get; set; }

        /// <summary>
        /// Date and time when the entity was soft deleted
        /// </summary>
        DateTime? DeletedAt { get; set; }

        /// <summary>
        /// User ID who deleted the entity
        /// </summary>
        Guid? DeletedBy { get; set; }
    }
}
