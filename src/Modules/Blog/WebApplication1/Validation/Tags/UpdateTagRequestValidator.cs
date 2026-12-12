using Blog.Api.Requests.Tags;
using FluentValidation;

namespace Blog.Api.Validation.Tags
{
    public class UpdateTagRequestValidator : AbstractValidator<UpdateTagRequest>
    {
        public UpdateTagRequestValidator()
        {
        }
    }
}