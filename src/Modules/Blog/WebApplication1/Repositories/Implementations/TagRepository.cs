using Blog.Api.Models;
using Blog.Api.Persistence;
using Blog.Api.Repositories.Implementations.Common;
using Blog.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Blog.Api.Repositories.Implementations
{
    public class TagRepository(BlogDbContext blogDbContext)
        : BaseRepository<Tag>(blogDbContext), ITagRepository
    {
        public Task<List<Tag>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            return blogDbContext.Tags
                .Where(x => ids.Contains(x.Id))
                .ToListAsync(cancellationToken);
        }
    }
}