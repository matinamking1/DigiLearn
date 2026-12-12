namespace Blog.Api.Dtos.Posts
{
    public sealed class PostListItemDto
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string Summary { get; init; } = null!;
        public string? CoverImageCardKey { get; init; }
        public DateTimeOffset? PublishedAt { get; init; }
    }
}