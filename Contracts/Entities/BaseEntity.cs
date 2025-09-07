namespace poc_tracking.Contracts.Entities
{
    /// <summary>
    /// Base abstract class for all entities
    /// </summary>
    public abstract class BaseEntity : IEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
