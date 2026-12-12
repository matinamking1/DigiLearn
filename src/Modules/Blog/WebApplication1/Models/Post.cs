using Blog.Api.Models.Enums;

namespace Blog.Api.Models
{
    public class Post
    {
        public Guid Id { get; set; }

        public required string Title { get; set; }
        public required string Slug { get; set; }
        public required string Summary { get; set; }
        public required string Content { get; set; }

        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }

        public required string CoverImageHeroKey { get; set; }
        public required string CoverImageCardKey { get; set; }

        public PostStatus Status { get; set; } = PostStatus.Draft;

        public bool IsFeatured { get; set; }

        public bool AllowComments { get; set; } = true;

        public required Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public required Guid AuthorId { get; set; }

        public ICollection<Tag> Tags { get; set; } = [];

        public ICollection<Comment> Comments { get; set; } = [];

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? PublishedAt { get; set; }
    }
}