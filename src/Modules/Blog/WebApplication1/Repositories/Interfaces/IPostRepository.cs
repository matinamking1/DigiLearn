using Blog.Api.Models;
using Blog.Api.Repositories.Interfaces.Common;

namespace Blog.Api.Repositories.Interfaces
{
    public interface IPostRepository : IRepository<Post>
    {
        public Task<bool> SlugExistsAsync(
            string slug,
            CancellationToken cancellationToken);
    }
}