using Blog.Api.Models;
using Blog.Api.Persistence;
using Blog.Api.Repositories.Implementations.Common;
using Blog.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Blog.Api.Repositories.Implementations
{
    public class PostRepository(BlogDbContext blogDbContext)
        : BaseRepository<Post>(blogDbContext), IPostRepository
    {
        public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken)
        {
            return blogDbContext.Posts
                .AnyAsync(x => x.Slug == slug, cancellationToken);
        }
    }
}