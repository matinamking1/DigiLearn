using Blog.Api.Models.Enums;

namespace Blog.Api.Models
{
    public class Post
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string Summary { get; set; } = null!;
        public string Content { get; set; } = null!;

        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? CoverImageUrl { get; set; }

        public PostStatus Status { get; set; }

        public bool IsFeatured { get; set; }
        public bool AllowComments { get; set; }

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public Guid AuthorId { get; set; }

        public ICollection<Tag> Tags { get; set; } = [];
        public ICollection<Comment> Comments { get; set; } = [];

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}