using Blog.Api.Requests.Posts;
using Blog.Api.Storage.Enums;
using Blog.Api.Storage.Policies;
using FluentValidation;

namespace Blog.Api.Validation.Posts
{
    public sealed class CreatePostRequestValidator
        : AbstractValidator<CreatePostRequest>
    {
        private const int MaxTitleLength = 200;
        private const int MaxSlugLength = 250;
        private const int MaxSummaryLength = 500;
        private const int MaxContentLength = 100_000;
        private const int MaxMetaTitleLength = 70;
        private const int MaxMetaDescriptionLength = 160;
        private const int MaxTagsCount = 10;

        private readonly PostImagePolicy _imagePolicy;

        public CreatePostRequestValidator(PostImagePolicy imagePolicy)
        {
            _imagePolicy = imagePolicy;

            ConfigureTitleRules();
            ConfigureSlugRules();
            ConfigureSummaryRules();
            ConfigureContentRules();
            ConfigureMetaTitleRules();
            ConfigureMetaDescriptionRules();

            ConfigureCoverImageRules();
            ConfigureCardImageRules();

            ConfigureCategoryRules();
            ConfigureTagRules();
        }

        private void ConfigureTitleRules()
        {
            RuleFor(x => x.Title)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Post title is required.")
                .WithErrorCode("BLOG_POST_TITLE_REQUIRED")
                .MaximumLength(MaxTitleLength)
                .WithMessage($"Post title cannot exceed {MaxTitleLength} characters.")
                .WithErrorCode("BLOG_POST_TITLE_TOO_LONG");
        }

        private void ConfigureSlugRules()
        {
            RuleFor(x => x.Slug)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Post slug is required.")
                .WithErrorCode("BLOG_POST_SLUG_REQUIRED")
                .MaximumLength(MaxSlugLength)
                .WithMessage($"Post slug cannot exceed {MaxSlugLength} characters.")
                .WithErrorCode("BLOG_POST_SLUG_TOO_LONG");
        }

        private void ConfigureSummaryRules()
        {
            RuleFor(x => x.Summary)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Post summary is required.")
                .WithErrorCode("BLOG_POST_SUMMARY_REQUIRED")
                .MaximumLength(MaxSummaryLength)
                .WithMessage($"Post summary cannot exceed {MaxSummaryLength} characters.")
                .WithErrorCode("BLOG_POST_SUMMARY_TOO_LONG");
        }

        private void ConfigureContentRules()
        {
            RuleFor(x => x.Content)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Post content is required.")
                .WithErrorCode("BLOG_POST_CONTENT_REQUIRED")
                .MaximumLength(MaxContentLength)
                .WithMessage($"Post content cannot exceed {MaxContentLength} characters.")
                .WithErrorCode("BLOG_POST_CONTENT_TOO_LONG");
        }

        private void ConfigureMetaTitleRules()
        {
            RuleFor(x => x.MetaTitle)
                .Cascade(CascadeMode.Stop)
                .Must(value =>
                    value is null || !string.IsNullOrWhiteSpace(value))
                .WithMessage("Meta title cannot contain only whitespace.")
                .WithErrorCode("BLOG_POST_META_TITLE_INVALID")
                .MaximumLength(MaxMetaTitleLength)
                .WithMessage($"Meta title cannot exceed {MaxMetaTitleLength} characters.")
                .WithErrorCode("BLOG_POST_META_TITLE_TOO_LONG");
        }

        private void ConfigureMetaDescriptionRules()
        {
            RuleFor(x => x.MetaDescription)
                .Cascade(CascadeMode.Stop)
                .Must(value =>
                    value is null || !string.IsNullOrWhiteSpace(value))
                .WithMessage("Meta description cannot contain only whitespace.")
                .WithErrorCode("BLOG_POST_META_DESCRIPTION_INVALID")
                .MaximumLength(MaxMetaDescriptionLength)
                .WithMessage($"Meta description cannot exceed {MaxMetaDescriptionLength} characters.")
                .WithErrorCode("BLOG_POST_META_DESCRIPTION_TOO_LONG");
        }

        private void ConfigureCoverImageRules()
        {
            RuleFor(x => x.CoverImage)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("Cover image is required.")
                .WithErrorCode("BLOG_POST_COVER_IMAGE_REQUIRED")
                .Must(file => file.Length > 0)
                .WithMessage("Cover image cannot be empty.")
                .WithErrorCode("BLOG_POST_COVER_IMAGE_EMPTY")
                .Must(file =>
                    file.Length <= _imagePolicy.GetMaxFileSize(
                        PostImageVariant.Hero))
                .WithMessage("Cover image exceeds the maximum allowed size.")
                .WithErrorCode("BLOG_POST_COVER_IMAGE_TOO_LARGE")
                .Must(_imagePolicy.IsAllowedImage)
                .WithMessage("Cover image format is not supported.")
                .WithErrorCode("BLOG_POST_COVER_IMAGE_INVALID_FORMAT");
        }

        private void ConfigureCardImageRules()
        {
            RuleFor(x => x.CardImage)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("Card image is required.")
                .WithErrorCode("BLOG_POST_CARD_IMAGE_REQUIRED")
                .Must(file => file.Length > 0)
                .WithMessage("Card image cannot be empty.")
                .WithErrorCode("BLOG_POST_CARD_IMAGE_EMPTY")
                .Must(file =>
                    file.Length <= _imagePolicy.GetMaxFileSize(
                        PostImageVariant.Card))
                .WithMessage("Card image exceeds the maximum allowed size.")
                .WithErrorCode("BLOG_POST_CARD_IMAGE_TOO_LARGE")
                .Must(_imagePolicy.IsAllowedImage)
                .WithMessage("Card image format is not supported.")
                .WithErrorCode("BLOG_POST_CARD_IMAGE_INVALID_FORMAT");
        }

        private void ConfigureCategoryRules()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category ID is required.")
                .WithErrorCode("BLOG_POST_CATEGORY_ID_REQUIRED");
        }

        private void ConfigureTagRules()
        {
            RuleFor(x => x.TagIds)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("Tag collection cannot be null.")
                .WithErrorCode("BLOG_POST_TAG_COLLECTION_REQUIRED")
                .Must(tags => tags.Count <= MaxTagsCount)
                .WithMessage($"Maximum {MaxTagsCount} tags are allowed.")
                .WithErrorCode("BLOG_POST_TAG_LIMIT_EXCEEDED")
                .Must(tags => tags.Distinct().Count() == tags.Count)
                .WithMessage("Duplicate tags are not allowed.")
                .WithErrorCode("BLOG_POST_DUPLICATE_TAGS");

            RuleForEach(x => x.TagIds)
                .NotEmpty()
                .WithMessage("Tag ID cannot be empty.")
                .WithErrorCode("BLOG_POST_TAG_ID_INVALID");
        }
    }
}