namespace Blog.Api.Responses.Common
{
    public class PagedResponse<T>(
        IReadOnlyList<T> Items,
        int PageNumber,
        int PageSize,
        long TotalCount)
    {
        public int TotalPages =>
            (int)Math.Ceiling(TotalCount / (double)PageSize);

        public bool HasPreviousPage =>
            PageNumber > 1;

        public bool HasNextPage =>
            PageNumber < TotalPages;
    }
}