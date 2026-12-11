using Blog.Api.Models;
using Blog.Api.Persistence;
using Blog.Api.Repositories.Implementations.Common;
using Blog.Api.Repositories.Interfaces;

namespace Blog.Api.Repositories.Implementations
{
    public class CommentRepository(BlogDbContext blogDbContext)
        : BaseRepository<Comment>(blogDbContext), ICommentRepository
    {
    }
}