namespace Blog.Api.Storage.Models
{
    public sealed record StoredImage(
        string Key,
        string Url,
        string ContentType,
        long Size);
}