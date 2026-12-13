namespace Blog.Api.Common.Pagination
{
    public class PagedResult<T>(
        IReadOnlyList<T> items,
        int pageNumber,
        int pageSize,
        long totalCount)
    {
        public IReadOnlyList<T> Items { get; } = items;

        public int PageNumber { get; } = pageNumber;

        public int PageSize { get; } = pageSize;

        public long TotalCount { get; } = totalCount;

        public int TotalPages =>
            (int)Math.Ceiling(TotalCount / (double)PageSize);

        public bool HasPreviousPage =>
            PageNumber > 1;

        public bool HasNextPage =>
            PageNumber < TotalPages;
    }
}