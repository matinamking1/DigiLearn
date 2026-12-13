using Blog.Api.Common.Pagination;
using Blog.Api.Mappings;
using Blog.Api.Models;
using Blog.Api.Persistence;
using Blog.Api.Repositories.Implementations.Common;
using Blog.Api.Repositories.Interfaces;
using Blog.Api.Requests.Posts;
using Blog.Api.Responses.Posts;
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

        public async Task<PagedResult<IndexPostResponse>> GetPagedAsync(
            IndexPostRequest request,
            CancellationToken cancellationToken = default)
        {
            var query = blogDbContext.Posts
                .AsNoTracking()
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchTerm = request.SearchTerm.Trim();

                query = query.Where(x =>
                    x.Title.Contains(searchTerm) ||
                    x.Summary.Contains(searchTerm));
            }

            // Category Filter
            if (request.CategoryId.HasValue)
            {
                query = query.Where(x =>
                    x.CategoryId == request.CategoryId.Value);
            }

            // Tag Filter
            if (request.TagId.HasValue)
            {
                query = query.Where(x =>
                    x.Tags.Any(tag => tag.Id == request.TagId.Value));
            }

            // Status Filter
            if (request.Status.HasValue)
            {
                query = query.Where(x =>
                    x.Status == request.Status.Value);
            }

            // Featured Filter
            if (request.IsFeatured.HasValue)
            {
                query = query.Where(x =>
                    x.IsFeatured == request.IsFeatured.Value);
            }

            // Author Filter
            if (request.AuthorId.HasValue)
            {
                query = query.Where(x =>
                    x.AuthorId == request.AuthorId.Value);
            }

            // Total Count
            var totalCount = await query.LongCountAsync(
                cancellationToken);

            // Pagination + Projection
            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => x.ToIndexResponse())
                .ToListAsync(cancellationToken);

            return new PagedResult<IndexPostResponse>(
                items,
                request.PageNumber,
                request.PageSize,
                totalCount);
        }
    }
}