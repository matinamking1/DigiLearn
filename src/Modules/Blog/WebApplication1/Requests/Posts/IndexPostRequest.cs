using Blog.Api.Models.Enums;
using Blog.Api.Requests.Common;

namespace Blog.Api.Requests.Posts
{
    public class IndexPostRequest : IPaginationRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? TagId { get; set; }
        public PostStatus? Status { get; set; }
        public bool? IsFeatured { get; set; }
        public Guid? AuthorId { get; set; }
    }
}