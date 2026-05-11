using System.Linq.Expressions;

namespace Tickets.Domain.Interfaces
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> AddAsync(TEntity entity);
        IQueryable<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity?> FindFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
        Task<bool> DeleteAsync(TEntity entity);
        Task<IList<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>> predicate,
            int take,
            int skip,
            string? search);
    }
}