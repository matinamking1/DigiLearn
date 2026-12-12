using Blog.Api.Storage.Enums;
using Blog.Api.Storage.Models;

namespace Blog.Api.Storage.Interfaces
{
    public interface IPostImageStorage
    {
        public Task<StoredImage> UploadAsync(
            Guid postId,
            IFormFile file,
            PostImageVariant variant,
            CancellationToken cancellationToken);

        public Task DeleteAsync(
            string key,
            CancellationToken cancellationToken);
    }
}