using Blog.Api.Common.Exceptions;
using Blog.Api.Mappings;
using Blog.Api.Models;
using Blog.Api.Models.Enums;
using Blog.Api.Repositories.Interfaces;
using Blog.Api.Repositories.Interfaces.Common;
using Blog.Api.Requests.Posts;
using Blog.Api.Responses.Common;
using Blog.Api.Responses.Posts;
using Blog.Api.Services.Admin.Interfaces;
using Blog.Api.Storage.Enums;
using Blog.Api.Storage.Interfaces;

namespace Blog.Api.Services.Admin.Implementations
{
    public class PostService(
        IPostRepository postRepository,
        ICategoryRepository categoryRepository,
        ITagRepository tagRepository,
        IUnitOfWork unitOfWork,
        IPostImageStorage imageStorage,
        ILogger<PostService> logger) : IPostService
    {
        public async Task<PagedResponse<IndexPostResponse>> IndexAsync(
            IndexPostRequest request,
            CancellationToken cancellationToken)
        {
            var posts = await postRepository.GetPagedAsync(
                request,
                cancellationToken);

            var items = posts.Items
                .ToList();

            var pagination = new PaginationMetadata
            {
                CurrentPage = posts.PageNumber,
                PageSize = posts.PageSize,
                TotalCount = posts.TotalCount,
                TotalPages = posts.TotalPages,
                HasNextPage = posts.HasNextPage,
                HasPreviousPage = posts.HasPreviousPage
            };

            return new PagedResponse<IndexPostResponse>
            {
                Items = items,
                Pagination = pagination,
                Links = []
            };
        }

        public async Task<CreatePostResponse> CreateAsync(
            CreatePostRequest request,
            Guid authorId,
            CancellationToken cancellationToken)
        {
            if (authorId == Guid.Empty)
                throw new ArgumentException("Invalid author ID.", nameof(authorId));

            var slug = request.Slug.Trim();

            var slugExists = await postRepository.SlugExistsAsync(
                slug,
                cancellationToken);

            if (slugExists)
                throw new ConflictException("Post slug already exists.");

            var category = await categoryRepository.GetByIdAsync(
                request.CategoryId,
                cancellationToken);

            if (category is null)
                throw new NotFoundException("Category not found.");

            if (!category.IsActive)
                throw new ConflictException("Category is inactive.");

            var tagIds = request.TagIds;

            var tags = tagIds.Count == 0
                ? []
                : await tagRepository.GetByIdsAsync(
                    tagIds,
                    cancellationToken);

            if (tags.Count != tagIds.Count)
                throw new NotFoundException(
                    "One or more tags were not found.");

            var postId = Guid.NewGuid();

            string? heroKey = null;
            string? cardKey = null;

            CreatePostResponse response;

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
                    Slug = slug,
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

                response = post.ToCreateResponse();

                postRepository.Add(post);

                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                List<string> imageKeys = new();

                if (heroKey != null)
                    imageKeys.Add(heroKey);

                if (cardKey != null)
                    imageKeys.Add(cardKey);

                await CleanupImagesAsync(imageKeys);

                throw;
            }

            return response;
        }

        public async Task UpdateAsync(
            Guid id,
            UpdatePostRequest request,
            CancellationToken cancellationToken)
        {
            var post = await postRepository.GetByIdAsync(
                id,
                cancellationToken);

            if (post is null)
                throw new NotFoundException("Post not found.");

            var slug = request.Slug.Trim();

            if (post.Slug != slug)
            {
                var slugExists = await postRepository.SlugExistsAsync(
                    slug,
                    cancellationToken);

                if (slugExists)
                    throw new ConflictException("Post slug already exists.");
            }

            var category = await categoryRepository.GetByIdAsync(
                request.CategoryId,
                cancellationToken);

            if (category is null)
                throw new NotFoundException("Category not found.");

            if (!category.IsActive)
                throw new ConflictException("Category is inactive.");

            var tagIds = request.TagIds;

            var tags = tagIds.Count == 0
                ? []
                : await tagRepository.GetByIdsAsync(
                    tagIds,
                    cancellationToken);

            if (tags.Count != tagIds.Count)
                throw new NotFoundException(
                    "One or more tags were not found.");

            var oldHeroKey = post.CoverImageHeroKey;
            var oldCardKey = post.CoverImageCardKey;

            string? newHeroKey = null;
            string? newCardKey = null;

            var heroReplaced = request.CoverImage is not null;
            var cardReplaced = request.CardImage is not null;

            try
            {
                if (heroReplaced)
                {
                    var heroImage = await imageStorage.UploadAsync(
                        id,
                        request.CoverImage!,
                        PostImageVariant.Hero,
                        cancellationToken);

                    newHeroKey = heroImage.Key;
                }

                if (cardReplaced)
                {
                    var cardImage = await imageStorage.UploadAsync(
                        id,
                        request.CardImage!,
                        PostImageVariant.Card,
                        cancellationToken);

                    newCardKey = cardImage.Key;
                }

                post.Title = request.Title.Trim();
                post.Slug = slug;
                post.Summary = request.Summary.Trim();
                post.Content = request.Content;

                post.MetaTitle = request.MetaTitle;
                post.MetaDescription = request.MetaDescription;

                if (heroReplaced)
                    post.CoverImageHeroKey = newHeroKey!;

                if (cardReplaced)
                    post.CoverImageCardKey = newCardKey!;

                post.CategoryId = category.Id;
                post.Category = category;

                post.Tags = tags;

                post.UpdatedAt = DateTimeOffset.UtcNow;

                post.IsFeatured = request.IsFeatured;
                post.AllowComments = request.AllowComments;

                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                List<string> imagesNewKey = new();

                if (newHeroKey != null)
                    imagesNewKey.Add(newHeroKey);

                if (newCardKey != null)
                    imagesNewKey.Add(newCardKey);

                await CleanupImagesAsync(imagesNewKey);

                throw;
            }

            List<string> imagesOldKey = new();

            if (heroReplaced)
                imagesOldKey.Add(oldHeroKey);

            if (cardReplaced)
                imagesOldKey.Add(oldCardKey);

            await CleanupImagesAsync(imagesOldKey);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var post = await postRepository.GetByIdAsync(
                id,
                cancellationToken);

            if (post is null)
                throw new NotFoundException("Post not found.");

            List<string> imagesKeys = new List<string>
            {
                post.CoverImageCardKey,
                post.CoverImageHeroKey
            };

            postRepository.Delete(post);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await CleanupImagesAsync(imagesKeys);
        }

        public async Task PublishAsync(Guid id, CancellationToken cancellationToken)
        {
            var post = await postRepository.GetByIdAsync(
                id,
                cancellationToken);

            if (post is null)
                throw new NotFoundException("Post not found.");

            post.Status = PostStatus.Published;

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken)
        {
            var post = await postRepository.GetByIdAsync(
                id,
                cancellationToken);

            if (post is null)
                throw new NotFoundException("Post not found.");

            post.Status = PostStatus.Archived;

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<ShowPostResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var post = await postRepository.GetByIdAsync(
                id,
                cancellationToken);

            if (post is null)
                throw new NotFoundException("Post not found.");

            return post.ToShowResponse();
        }

        private async Task CleanupImagesAsync(IList<string> imagesKey)
        {
            foreach (var key in imagesKey)
            {
                try
                {
                    await imageStorage.DeleteAsync(
                        key,
                        CancellationToken.None);
                }
                catch (Exception exception)
                {
                    logger.LogError(
                        exception,
                        "Failed to clean up uploaded image. ImageKey: {ImageKey}",
                        key);
                }
            }
        }
    }
}