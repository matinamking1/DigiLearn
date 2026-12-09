using Blog.Api.Requests.Common;
using Blog.Api.Responses.Common;

namespace Blog.Api.Repositories.Interfaces.Common
{
    public interface IPagedRepository<T> where T : class
    {
        public Task<PagedResponse<T>> GetPagedAsync(
            IPaginationRequest request,
            CancellationToken cancellationToken = default);
    }
}