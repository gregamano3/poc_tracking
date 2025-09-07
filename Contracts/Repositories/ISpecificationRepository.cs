using poc_tracking.Contracts.Entities;

namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Repository interface that supports the specification pattern
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    public interface ISpecificationRepository<TEntity> where TEntity : class, IEntity
    {
        /// <summary>
        /// Gets entities based on a specification
        /// </summary>
        /// <param name="specification">The specification</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Collection of entities matching the specification</returns>
        Task<IEnumerable<TEntity>> GetAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the first entity matching the specification
        /// </summary>
        /// <param name="specification">The specification</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The first matching entity or null</returns>
        Task<TEntity?> FirstOrDefaultAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

        /// <summary>
        /// Counts entities matching the specification
        /// </summary>
        /// <param name="specification">The specification</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of matching entities</returns>
        Task<int> CountAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if any entity matches the specification
        /// </summary>
        /// <param name="specification">The specification</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if any entity matches, false otherwise</returns>
        Task<bool> AnyAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);
    }
}
