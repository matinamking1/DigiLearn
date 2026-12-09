using Blog.Api.Requests.Common;
using Blog.Api.Responses.Common;
using Microsoft.EntityFrameworkCore;

namespace Blog.Api.Persistence.Extensions
{
    public static class PaginationExtensions
    {
        public static async Task<PagedResponse<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query,
            IPaginationRequest request,
            CancellationToken cancellationToken = default)
        {
            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResponse<T>(
                items,
                request.PageNumber,
                request.PageSize,
                totalCount);
        }
    }
}