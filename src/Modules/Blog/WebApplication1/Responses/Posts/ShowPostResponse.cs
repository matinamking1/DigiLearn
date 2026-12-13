namespace Blog.Api.Responses.Posts
{
    public sealed record ShowPostResponse(
        string Title,
        string Slug,
        string Summary,
        string Content,
        string? MetaTitle,
        string? MetaDescription,
        string CoverImageHeroKey,
        string CoverImageCardKey,
        string Status,
        bool IsFeatured,
        bool AllowComments,
        string Category,
        string CreatedAt,
        string? UpdatedAt,
        string? PublishedAt);
}