using Blog.Api.Models;
using Blog.Api.Repositories.Interfaces.Common;
using Blog.Api.Requests.Posts;
using Blog.Api.Responses.Posts;

namespace Blog.Api.Repositories.Interfaces
{
    public interface IPostRepository : IRepository<Post>, IPagedRepository<IndexPostResponse, IndexPostRequest>
    {
        public Task<bool> SlugExistsAsync(
            string slug,
            CancellationToken cancellationToken);
    }
}