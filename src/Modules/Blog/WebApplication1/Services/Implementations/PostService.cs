using Blog.Api.Common.Exceptions;
using Blog.Api.Common.Pagination;
using Blog.Api.Dtos.Posts;
using Blog.Api.Mappings;
using Blog.Api.Models;
using Blog.Api.Models.Enums;
using Blog.Api.Repositories.Interfaces;
using Blog.Api.Repositories.Interfaces.Common;
using Blog.Api.Requests.Posts;
using Blog.Api.Responses.Posts;
using Blog.Api.Services.Interfaces;
using Blog.Api.Storage.Enums;
using Blog.Api.Storage.Interfaces;

namespace Blog.Api.Services.Implementations
{
    public class PostService(
        IPostRepository postRepository,
        ICategoryRepository categoryRepository,
        ITagRepository tagRepository,
        IUnitOfWork unitOfWork,
        IPostImageStorage imageStorage) : IPostService
    {
        public async Task<CreatePostResponse> CreateAsync(
            CreatePostRequest request,
            Guid authorId,
            CancellationToken cancellationToken)
        {
            var slugExists = await postRepository.SlugExistsAsync(
                request.Slug,
                cancellationToken);

            if (slugExists)
                throw new ConflictException("Post slug already exists.");

            var category = await categoryRepository.GetByIdAsync(
                request.CategoryId,
                cancellationToken);

            if (category is null || !category.IsActive)
                throw new NotFoundException("Active category not found.");

            var tagIds = request.TagIds.Distinct().ToList();

            var tags = tagIds.Count == 0
                ? []
                : await tagRepository.GetByIdsAsync(
                    tagIds,
                    cancellationToken);

            if (tags.Count != tagIds.Count)
                throw new NotFoundException("One or more tags were not found.");

            var postId = Guid.NewGuid();

            string? heroKey = null;
            string? cardKey = null;

            try
            {
                var heroImage = await imageStorage.UploadAsync(
                    postId,
                    request.CoverImage,
                    PostImageVariant.Hero,
                    cancellationToken);

                heroKey = heroImage.Key;

                var cardImage = await imageStorage.UploadAsync(
                    postId,
                    request.CardImage,
                    PostImageVariant.Card,
                    cancellationToken);

                cardKey = cardImage.Key;

                var post = new Post
                {
                    Id = postId,
                    Title = request.Title.Trim(),
                    Slug = request.Slug,
                    Summary = request.Summary.Trim(),
                    Content = request.Content,

                    MetaTitle = request.MetaTitle,
                    MetaDescription = request.MetaDescription,

                    CoverImageHeroKey = heroKey,
                    CoverImageCardKey = cardKey,

                    Status = PostStatus.Draft,

                    IsFeatured = false,
                    AllowComments = true,

                    CategoryId = category.Id,
                    Category = category,

                    AuthorId = authorId,

                    Tags = tags,

                    CreatedAt = DateTimeOffset.UtcNow
                };

                postRepository.Add(post);

                await unitOfWork.SaveChangesAsync(cancellationToken);

                return post.ToDetailsResponse();
            }
            catch
            {
                await CleanupImagesAsync(heroKey, cardKey);

                throw;
            }
        }

        public Task UpdateAsync(Guid id, UpdatePostRequest request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task PublishAsync(Guid id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task ArchiveAsync(Guid id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<CreatePostResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<CreatePostResponse?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<PostListItemDto>> GetPublishedPostsAsync(IndexPostRequest request,
            CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        private async Task CleanupImagesAsync(
            string? heroKey,
            string? cardKey)
        {
            foreach (var key in new[] { heroKey, cardKey })
            {
                if (key is null)
                    continue;

                try
                {
                    await imageStorage.DeleteAsync(
                        key,
                        CancellationToken.None);
                }
                catch
                {
                    // Log cleanup failure.
                    // Do not hide the original exception.
                }
            }
        }
    }
}