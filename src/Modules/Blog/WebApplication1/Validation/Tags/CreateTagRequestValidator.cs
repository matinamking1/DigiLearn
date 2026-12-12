using Blog.Api.Requests.Tags;
using FluentValidation;

namespace Blog.Api.Validation.Tags
{
    public class CreateTagRequestValidator : AbstractValidator<CreateTagRequest>
    {
        public CreateTagRequestValidator()
        {
        }
    }
}