using Blog.Api.Requests.Comments;
using FluentValidation;

namespace Blog.Api.Validation.Comments
{
    public class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
    {
        public CreateCommentRequestValidator()
        {
        }
    }
}