namespace Blog.Api.Responses.Common
{
    public sealed class ApiLink
    {
        public string Rel { get; init; } = null!;
        public string Href { get; init; } = null!;
    }
}