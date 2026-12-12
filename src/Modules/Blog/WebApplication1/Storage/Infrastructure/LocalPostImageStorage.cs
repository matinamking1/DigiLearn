using Blog.Api.Storage.Enums;
using Blog.Api.Storage.Interfaces;
using Blog.Api.Storage.Models;
using Blog.Api.Storage.Options;
using Blog.Api.Storage.Policies;
using Microsoft.Extensions.Options;

namespace Blog.Api.Storage.Infrastructure
{
    public sealed class LocalPostImageStorage(
        IWebHostEnvironment environment,
        IOptions<PostImageStorageOptions> options,
        PostImagePolicy imagePolicy)
        : IPostImageStorage
    {
        private readonly string _keyPrefix =
            $"{NormalizeDirectoryName(options.Value.DirectoryName)}/";

        private readonly string _postsRootPath =
            BuildStorageRootPath(environment, options.Value.DirectoryName);

        public async Task<StoredImage> UploadAsync(
            Guid postId,
            IFormFile file,
            PostImageVariant variant,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(file);

            if (postId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Invalid post ID.",
                    nameof(postId));
            }

            if (!Enum.IsDefined(variant))
            {
                throw new ArgumentOutOfRangeException(nameof(variant));
            }

            cancellationToken.ThrowIfCancellationRequested();

            // 1. Validate file size

            if (file.Length == 0)
            {
                throw new InvalidOperationException("File is empty.");
            }

            var maxFileSize = imagePolicy.GetMaxFileSize(variant);

            if (file.Length > maxFileSize)
            {
                throw new InvalidOperationException(
                    "File size exceeds the limit.");
            }

            // 2. Validate file extension and content type

            if (!imagePolicy.IsAllowedImage(file))
            {
                throw new InvalidOperationException(
                    "Unsupported image format.");
            }

            var extension = Path.GetExtension(file.FileName);

            // 3. Generate a unique file name

            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

            // 4. Generate relative path

            var relativePath = Path.Combine(
                postId.ToString("N"),
                variant.ToString().ToLowerInvariant(),
                fileName);

            // 5. Generate full physical path

            var fullPath = Path.GetFullPath(
                Path.Combine(_postsRootPath, relativePath));

            EnsureInsideStorageRoot(fullPath);

            // 6. Create directory

            Directory.CreateDirectory(
                Path.GetDirectoryName(fullPath)!);

            long storedSize;

            try
            {
                // 7. Write file to disk

                await using var stream = new FileStream(
                    fullPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 81920,
                    useAsync: true);

                await file.CopyToAsync(
                    stream,
                    cancellationToken);

                // Validate actual written size as well.

                storedSize = stream.Length;

                if (storedSize == 0 || storedSize > maxFileSize)
                {
                    throw new InvalidOperationException(
                        "Stored image size is invalid.");
                }
            }
            catch
            {
                // Best-effort cleanup of partially uploaded file.

                TryDeleteFile(fullPath);

                throw;
            }

            // 8. Generate storage key and public URL

            var key = _keyPrefix + relativePath.Replace('\\', '/');

            var url = $"/{key}";

            return new StoredImage(
                key,
                url,
                file.ContentType,
                storedSize);
        }

        public Task DeleteAsync(
            string key,
            CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);

            cancellationToken.ThrowIfCancellationRequested();

            var fullPath = ResolveFullPath(key);

            // Deleting an already deleted file is harmless.

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }

        private string ResolveFullPath(string key)
        {
            if (!key.StartsWith(_keyPrefix, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Invalid storage key.",
                    nameof(key));
            }

            var relativePath = key[_keyPrefix.Length..];

            if (string.IsNullOrWhiteSpace(relativePath))
            {
                throw new ArgumentException(
                    "Invalid storage key.",
                    nameof(key));
            }

            // Reject traversal segments before resolving the path.

            var segments = relativePath.Split(
                ['/', '\\'],
                StringSplitOptions.RemoveEmptyEntries);

            if (segments.Any(segment =>
                    segment is "." or ".."))
            {
                throw new ArgumentException(
                    "Invalid storage key.",
                    nameof(key));
            }

            var normalizedPath = relativePath
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            if (Path.IsPathRooted(normalizedPath))
            {
                throw new ArgumentException(
                    "Invalid storage key.",
                    nameof(key));
            }

            var fullPath = Path.GetFullPath(
                Path.Combine(_postsRootPath, normalizedPath));

            EnsureInsideStorageRoot(fullPath);

            return fullPath;
        }

        private void EnsureInsideStorageRoot(string fullPath)
        {
            EnsurePathIsChildOf(_postsRootPath, fullPath);
        }

        private static void EnsurePathIsChildOf(
            string rootPath,
            string fullPath)
        {
            var relativePath = Path.GetRelativePath(
                rootPath,
                fullPath);

            var comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            if (Path.IsPathRooted(relativePath)
                || relativePath.Equals(".", comparison)
                || relativePath.Equals("..", comparison)
                || relativePath.StartsWith(
                    $"..{Path.DirectorySeparatorChar}",
                    comparison))
            {
                throw new InvalidOperationException(
                    "Invalid storage path.");
            }
        }

        private static string BuildStorageRootPath(
            IWebHostEnvironment environment,
            string directoryName)
        {
            var webRootPath = Path.GetFullPath(
                environment.WebRootPath
                ?? Path.Combine(environment.ContentRootPath, "wwwroot"));

            var normalizedDirectory = NormalizeDirectoryName(directoryName);

            var storageRootPath = Path.GetFullPath(
                Path.Combine(
                    webRootPath,
                    normalizedDirectory.Replace(
                        '/',
                        Path.DirectorySeparatorChar)));

            // Storage directory must remain inside wwwroot.

            EnsurePathIsChildOf(webRootPath, storageRootPath);

            return storageRootPath;
        }

        private static string NormalizeDirectoryName(string directoryName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directoryName);

            if (Path.IsPathRooted(directoryName))
            {
                throw new InvalidOperationException(
                    "Storage directory must be relative.");
            }

            var normalized = directoryName
                .Replace('\\', '/')
                .Trim('/');

            var segments = normalized.Split(
                '/',
                StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length == 0 ||
                segments.Any(segment =>
                    segment is "." or ".." ||
                    segment.Contains(':')))
            {
                throw new InvalidOperationException(
                    "Invalid storage directory configuration.");
            }

            return string.Join('/', segments);
        }

        private static void TryDeleteFile(string fullPath)
        {
            try
            {
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch
            {
                // Do not hide the original upload exception.
            }
        }
    }
}