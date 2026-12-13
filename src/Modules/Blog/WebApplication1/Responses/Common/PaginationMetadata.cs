namespace Blog.Api.Responses.Common
{
    public class PaginationMetadata
    {
        public int CurrentPage { get; init; }
        public int PageSize { get; init; }
        public long TotalCount { get; init; }
        public int TotalPages { get; init; }
        public bool HasPreviousPage { get; init; }
        public bool HasNextPage { get; init; }
    }
}