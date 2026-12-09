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

        public string CoverImageOriginalKey { get; set; }
        public string CoverImageHeroKey { get; set; }
        public string CoverImageCardKey { get; set; }

        public PostStatus Status { get; set; }

        public bool IsFeatured { get; set; } = false;

        public bool AllowComments { get; set; } = true;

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