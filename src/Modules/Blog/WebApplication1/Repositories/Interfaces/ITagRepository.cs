using Blog.Api.Models;
using Blog.Api.Repositories.Interfaces.Common;

namespace Blog.Api.Repositories.Interfaces
{
    public interface ITagRepository : IRepository<Tag>
    {
        public Task<List<Tag>> GetByIdsAsync(
            IReadOnlyCollection<Guid> ids,
            CancellationToken cancellationToken);
    }
}