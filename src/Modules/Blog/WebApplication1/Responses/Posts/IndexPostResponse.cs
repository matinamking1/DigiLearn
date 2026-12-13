using Blog.Api.Models.Enums;

namespace Blog.Api.Responses.Posts
{
    public class IndexPostResponse
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = null!;
        public string Slug { get; init; } = null!;
        public string Summary { get; init; } = null!;
        public string CoverImageCardKey { get; init; } = null!;
        public string CategoryName { get; init; } = null!;
        public PostStatus Status { get; init; }
        public bool IsFeatured { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset? PublishedAt { get; init; }
    }
}