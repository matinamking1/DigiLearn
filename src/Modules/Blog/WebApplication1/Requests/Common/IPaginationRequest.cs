namespace Blog.Api.Requests.Common
{
    public interface IPaginationRequest
    {
        public int PageNumber { get; }
        public int PageSize { get; }
    }
}