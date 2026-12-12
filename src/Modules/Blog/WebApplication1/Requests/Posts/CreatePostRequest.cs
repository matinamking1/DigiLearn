namespace Blog.Api.Requests.Posts
{
    public sealed class CreatePostRequest
    {
        public string Title { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string Summary { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public IFormFile CoverImage { get; set; } = null!;
        public IFormFile CardImage { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public List<Guid> TagIds { get; set; } = [];
    }
}