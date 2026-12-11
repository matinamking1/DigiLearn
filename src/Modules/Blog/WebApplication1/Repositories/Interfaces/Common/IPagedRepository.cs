using Blog.Api.Common.Pagination;
using Blog.Api.Requests.Common;

namespace Blog.Api.Repositories.Interfaces.Common
{
    public interface IPagedRepository<T> where T : class
    {
        public Task<PagedResult<T>> GetPagedAsync(
            IPaginationRequest request,
            CancellationToken cancellationToken = default);
    }
}