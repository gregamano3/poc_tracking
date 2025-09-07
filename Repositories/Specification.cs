using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using System.Linq.Expressions;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Specification implementation for complex queries
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    public class Specification<TEntity> : ISpecification<TEntity> where TEntity : class, IEntity
    {
        public Expression<Func<TEntity, bool>>? Criteria { get; }
        public List<Expression<Func<TEntity, object>>> Includes { get; } = new();
        public List<string> IncludeStrings { get; } = new();
        public Expression<Func<TEntity, object>>? OrderBy { get; private set; }
        public Expression<Func<TEntity, object>>? OrderByDescending { get; private set; }
        public Expression<Func<TEntity, object>>? ThenBy { get; private set; }
        public Expression<Func<TEntity, object>>? ThenByDescending { get; private set; }
        public int Take { get; private set; }
        public int Skip { get; private set; }
        public bool IsPagingEnabled { get; private set; }

        public Specification(Expression<Func<TEntity, bool>>? criteria = null)
        {
            Criteria = criteria;
        }

        public void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        public void AddInclude(string includeString)
        {
            IncludeStrings.Add(includeString);
        }

        public void ApplyOrderBy(Expression<Func<TEntity, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }

        public void ApplyOrderByDescending(Expression<Func<TEntity, object>> orderByDescendingExpression)
        {
            OrderByDescending = orderByDescendingExpression;
        }

        public void ApplyThenBy(Expression<Func<TEntity, object>> thenByExpression)
        {
            ThenBy = thenByExpression;
        }

        public void ApplyThenByDescending(Expression<Func<TEntity, object>> thenByDescendingExpression)
        {
            ThenByDescending = thenByDescendingExpression;
        }

        public void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }
    }
}
