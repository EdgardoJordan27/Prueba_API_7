using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Tickets.Domain.Entities;
using Tickets.Domain.Interfaces;

namespace Tickets.Infrastructure.Persistence
{
    public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity>
        where TEntity : BaseEntity
    {
        protected readonly AppDbContext _context;

        public BaseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TEntity?> AddAsync(TEntity entity)
        {
            var result = await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();

            if (result == null || entity.Id == 0)
                return null;

            return entity;
        }

        public IQueryable<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return _context.Set<TEntity>().Where(predicate).AsQueryable();
        }

        public async Task<TEntity?> FindFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await _context.Set<TEntity>().FirstOrDefaultAsync(predicate);
        }

        public async Task<bool> DeleteAsync(TEntity entity)
        {
            entity.IsDeleted = true;
            _context.Set<TEntity>().Update(entity);
            var result = await _context.SaveChangesAsync();
            return result >= 1;
        }

        public virtual async Task<IList<TEntity>> GetAllAsync(
            Expression<Func<TEntity, bool>> predicate,
            int take,
            int skip,
            string? search)
        {
            var query = _context.Set<TEntity>().Where(predicate);
            return await query.Skip(skip).Take(take).ToListAsync();
        }
    }
}