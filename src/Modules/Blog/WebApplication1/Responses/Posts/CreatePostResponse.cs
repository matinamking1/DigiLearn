namespace Blog.Api.Responses.Posts
{
    public sealed record CreatePostResponse(
        Guid Id,
        string Slug);
}