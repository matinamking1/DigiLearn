using Blog.Api.Models;
using Blog.Api.Persistence;
using Blog.Api.Repositories.Implementations.Common;
using Blog.Api.Repositories.Interfaces;

namespace Blog.Api.Repositories.Implementations
{
    public class CategoryRepository(BlogDbContext blogDbContext)
        : BaseRepository<Category>(blogDbContext), ICategoryRepository
    {
    }
}