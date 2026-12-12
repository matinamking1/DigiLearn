using Blog.Api.Models;
using Blog.Api.Responses.Posts;

namespace Blog.Api.Mappings
{
    public static class PostMappingExtensions
    {
        public static CreatePostResponse ToDetailsResponse(
            this Post post)
        {
            return new CreatePostResponse(
                post.Id,
                post.Slug
            );
        }
    }
}