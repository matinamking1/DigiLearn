using Blog.Api.Persistence;
using Blog.Api.Repositories.Interfaces.Common;

namespace Blog.Api.Repositories.Implementations.Common
{
    public abstract class BaseRepository<T>(BlogDbContext blogDbContext) : IRepository<T> where T : class
    {
        public ValueTask<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return blogDbContext.Set<T>()
                .FindAsync([id], cancellationToken);
        }

        public void Add(T entity)
        {
            blogDbContext.Set<T>().Add(entity);
        }

        public void Update(T entity)
        {
            blogDbContext.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            blogDbContext.Set<T>().Remove(entity);
        }
    }
}