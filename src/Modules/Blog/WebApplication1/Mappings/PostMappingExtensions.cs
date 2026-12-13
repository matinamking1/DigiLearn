using System.Globalization;
using Blog.Api.Dtos.Posts;
using Blog.Api.Models;
using Blog.Api.Responses.Posts;

namespace Blog.Api.Mappings
{
    public static class PostMappingExtensions
    {
        public static CreatePostResponse ToCreateResponse(
            this Post post)
        {
            return new CreatePostResponse(
                post.Id,
                post.Slug
            );
        }

        public static ShowPostResponse ToShowResponse(
            this Post post)
        {
            return new ShowPostResponse(
                post.Title,
                post.Slug,
                post.Summary,
                post.Content,
                post?.MetaTitle,
                post?.MetaDescription,
                post.CoverImageHeroKey,
                post.CoverImageCardKey,
                post.Status.ToString(),
                post.IsFeatured,
                post.AllowComments,
                post.Category.Name,
                post.CreatedAt.ToString(CultureInfo.InvariantCulture),
                post?.UpdatedAt.ToString(),
                post?.PublishedAt.ToString()
            );
        }

        public static IndexPostResponse ToIndexResponse(
            this Post post)
        {
            return new IndexPostResponse
            {
                Id = post.Id,
                Title = post.Title,
                Slug = post.Slug,
                Summary = post.Summary,
                CoverImageCardKey = post.CoverImageCardKey,
                CategoryName = post.Category.Name,
                Status = post.Status,
                IsFeatured = post.IsFeatured,
                CreatedAt = post.CreatedAt,
                PublishedAt = post.PublishedAt
            };
        }
    }
}