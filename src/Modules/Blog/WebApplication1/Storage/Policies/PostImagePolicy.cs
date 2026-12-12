using Blog.Api.Storage.Enums;
using Blog.Api.Storage.Options;
using Microsoft.Extensions.Options;

namespace Blog.Api.Storage.Policies
{
    public sealed class PostImagePolicy(
        IOptions<PostImageStorageOptions> options)
    {
        private readonly PostImageStorageOptions _options = options.Value;

        public long GetMaxFileSize(PostImageVariant variant)
        {
            return variant switch
            {
                PostImageVariant.Hero =>
                    _options.MaxCoverImageSizeBytes,

                PostImageVariant.Card =>
                    _options.MaxCardImageSizeBytes,

                _ => _options.MaxOtherImageSizeBytes
            };
        }

        public bool IsAllowedImage(IFormFile? file)
        {
            if (file is null)
                return false;

            var extension = Path.GetExtension(file.FileName);

            var match = _options.AllowedExtensions
                .FirstOrDefault(x =>
                    string.Equals(
                        x.Key,
                        extension,
                        StringComparison.OrdinalIgnoreCase));

            if (match.Key is null)
                return false;

            return string.Equals(
                file.ContentType,
                match.Value,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}