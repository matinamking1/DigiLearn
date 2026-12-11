namespace Blog.Api.Responses.Common
{
    public sealed class PagedResponse<T>
    {
        public IReadOnlyCollection<T> Items { get; init; }
            = [];

        public PaginationMetadata Pagination { get; init; }
            = null!;

        public IReadOnlyCollection<ApiLink> Links { get; init; }
            = [];
    }
}