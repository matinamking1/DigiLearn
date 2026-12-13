using Blog.Api.Common.Pagination;
using Blog.Api.Requests.Common;

namespace Blog.Api.Repositories.Interfaces.Common
{
    public interface IPagedRepository<TResponse, in TRequest>
        where TResponse : class where TRequest : IPaginationRequest
    {
        public Task<PagedResult<TResponse>> GetPagedAsync(
            TRequest request,
            CancellationToken cancellationToken = default);
    }
}