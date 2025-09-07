using Microsoft.EntityFrameworkCore;
using poc_tracking.Contracts.Entities;
using poc_tracking.Contracts.Repositories;
using poc_tracking.Data;
using poc_tracking.Models;

namespace poc_tracking.Repositories
{
    /// <summary>
    /// Unit of Work implementation for managing transactions and repositories
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<TEntity> Repository<TEntity>() where TEntity : class, IEntity
        {
            var type = typeof(TEntity);
            
            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = new BaseRepository<TEntity>(_context);
            }

            return (IRepository<TEntity>)_repositories[type];
        }

        public IReadOnlyRepository<TEntity> ReadOnlyRepository<TEntity>() where TEntity : class, IEntity
        {
            var type = typeof(IReadOnlyRepository<TEntity>);
            
            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = new ReadOnlyRepository<TEntity>(_context);
            }

            return (IReadOnlyRepository<TEntity>)_repositories[type];
        }

        public ISpecificationRepository<TEntity> SpecificationRepository<TEntity>() where TEntity : class, IEntity
        {
            var type = typeof(ISpecificationRepository<TEntity>);
            
            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = new SpecificationRepository<TEntity>(_context);
            }

            return (ISpecificationRepository<TEntity>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            return new Transaction(transaction);
        }

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(Func<Task<TResult>> func, CancellationToken cancellationToken = default)
        {
            using var transaction = await BeginTransactionAsync(cancellationToken);
            try
            {
                var result = await func();
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
        {
            using var transaction = await BeginTransactionAsync(cancellationToken);
            try
            {
                await action();
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
