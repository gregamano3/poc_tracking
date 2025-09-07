using System.Linq.Expressions;
using poc_tracking.Contracts.Entities;

namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Specification pattern interface for complex queries
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    public interface ISpecification<TEntity> where TEntity : class, IEntity
    {
        /// <summary>
        /// The criteria expression
        /// </summary>
        Expression<Func<TEntity, bool>>? Criteria { get; }

        /// <summary>
        /// List of include expressions for eager loading
        /// </summary>
        List<Expression<Func<TEntity, object>>> Includes { get; }

        /// <summary>
        /// List of string-based includes for eager loading
        /// </summary>
        List<string> IncludeStrings { get; }

        /// <summary>
        /// Ordering expression
        /// </summary>
        Expression<Func<TEntity, object>>? OrderBy { get; }

        /// <summary>
        /// Descending ordering expression
        /// </summary>
        Expression<Func<TEntity, object>>? OrderByDescending { get; }

        /// <summary>
        /// Then by ordering expression
        /// </summary>
        Expression<Func<TEntity, object>>? ThenBy { get; }

        /// <summary>
        /// Then by descending ordering expression
        /// </summary>
        Expression<Func<TEntity, object>>? ThenByDescending { get; }

        /// <summary>
        /// Number of items to take
        /// </summary>
        int Take { get; }

        /// <summary>
        /// Number of items to skip
        /// </summary>
        int Skip { get; }

        /// <summary>
        /// Indicates if paging is enabled
        /// </summary>
        bool IsPagingEnabled { get; }
    }
}
