namespace Blog.Api.Storage.Options
{
    public sealed class PostImageStorageOptions
    {
        public const string SectionName = "PostImageStorage";

        public string DirectoryName { get; set; } = "uploads/posts";

        public long MaxCoverImageSizeBytes { get; set; }
            = 5 * 1024 * 1024;

        public long MaxCardImageSizeBytes { get; set; }
            = 2 * 1024 * 1024;

        public long MaxOtherImageSizeBytes { get; set; }
            = 5 * 1024 * 1024;

        public Dictionary<string, string> AllowedExtensions { get; set; }
            = new()
            {
                [".jpg"] = "image/jpeg",
                [".jpeg"] = "image/jpeg",
                [".png"] = "image/png",
                [".webp"] = "image/webp"
            };
    }
}