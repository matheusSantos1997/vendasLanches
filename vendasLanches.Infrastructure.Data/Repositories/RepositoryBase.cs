using Microsoft.EntityFrameworkCore;
using vendasLanches.Domain.Interfaces.Repositories;
using vendasLanches.Infrastructure.Data.Context;

namespace vendasLanches.Infrastructure.Data.Repositories
{
    public abstract class RepositoryBase<TEntity>
    : IRepository<TEntity> where TEntity : class
    {
        protected readonly AppDbContext _appDbContext;
        protected readonly DbSet<TEntity> _dbSet;

        public RepositoryBase(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext ?? throw new ArgumentNullException(nameof(appDbContext));
            _dbSet = _appDbContext.Set<TEntity>();
        }

        public async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        public async Task<TEntity?> GetByIdAsync(long? id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(id, cancellationToken);
        }
        
        public void Add(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public void Dispose()
        {
            _appDbContext.Dispose();
        }
    }
}