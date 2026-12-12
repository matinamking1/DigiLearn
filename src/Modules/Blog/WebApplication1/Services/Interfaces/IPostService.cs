using Blog.Api.Common.Pagination;
using Blog.Api.Dtos.Posts;
using Blog.Api.Requests.Posts;
using Blog.Api.Responses.Posts;

namespace Blog.Api.Services.Interfaces
{
    public interface IPostService
    {
        public Task<CreatePostResponse> CreateAsync(
            CreatePostRequest request,
            Guid authorId,
            CancellationToken cancellationToken);

        public Task UpdateAsync(
            Guid id,
            UpdatePostRequest request,
            CancellationToken cancellationToken);

        public Task<int> DeleteAsync(
            Guid id,
            CancellationToken cancellationToken);

        public Task PublishAsync(
            Guid id,
            CancellationToken cancellationToken);

        public Task ArchiveAsync(
            Guid id,
            CancellationToken cancellationToken);

        public Task<CreatePostResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);

        public Task<CreatePostResponse?> GetBySlugAsync(
            string slug,
            CancellationToken cancellationToken);

        public Task<PagedResult<PostListItemDto>> GetPublishedPostsAsync(
            IndexPostRequest request,
            CancellationToken cancellationToken);
    }
}