using Blog.Api.Requests.Posts;
using Blog.Api.Responses.Common;
using Blog.Api.Responses.Posts;

namespace Blog.Api.Services.Admin.Interfaces
{
    public interface IPostService
    {
        public Task<PagedResponse<IndexPostResponse>> IndexAsync(
            IndexPostRequest request,
            CancellationToken cancellationToken);

        public Task<CreatePostResponse> CreateAsync(
            CreatePostRequest request,
            Guid authorId,
            CancellationToken cancellationToken);

        public Task UpdateAsync(
            Guid id,
            UpdatePostRequest request,
            CancellationToken cancellationToken);

        public Task DeleteAsync(
            Guid id,
            CancellationToken cancellationToken);

        public Task PublishAsync(
            Guid id,
            CancellationToken cancellationToken);

        public Task ArchiveAsync(
            Guid id,
            CancellationToken cancellationToken);

        public Task<ShowPostResponse> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);
    }
}