using Blog.Api.Persistence;
using Blog.Api.Repositories.Interfaces.Common;

namespace Blog.Api.Repositories.Implementations.Common
{
    public sealed class UnitOfWork(BlogDbContext blogDbContext) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return blogDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}