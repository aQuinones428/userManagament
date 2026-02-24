using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using userManagament_Domain.Interfaces.Repositories;
using UserManagament_Infrastucture.Context;

namespace Asopmen_Authenticator_Infrastucture.Context
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly userDataContext _context;
        private readonly DbSet<TEntity> _dbSet;
        private bool disposedValue = false;


        public Repository(userDataContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }
            

        public virtual void add(TEntity entity)
        {
            _context.Add(entity);
            _context.SaveChanges();
        }

        public virtual async Task<TEntity> addAsync(TEntity entity)
        {
            await _context.AddAsync(entity);    
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<TEntity> updateAsync(TEntity entity)   
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }


        public virtual async Task<IEnumerable<TEntity>> GetAll()
        {
            IQueryable<TEntity> query = _dbSet;
            return await query.ToListAsync().ConfigureAwait(true);
        }

        public virtual async Task<TEntity> GetAsync(Expression<Func<TEntity, bool>> predicate)
        {
            IQueryable<TEntity> query = _dbSet;
            return await query.Where(predicate).FirstOrDefaultAsync().ConfigureAwait(false);
        }

        public void Dispose()
        {
            Dispose(true);
        }

        protected virtual void Dispose(bool disposed)
        {
            if (!disposedValue)
            {
                if (disposed)
                {
                    _context.Dispose();
                }
            }
            disposedValue = true;
        }
    }
}
