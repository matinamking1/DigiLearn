using Blog.Api.Requests.Posts;
using FluentValidation;

namespace Blog.Api.Validation.Posts
{
    public class UpdatePostRequestValidator : AbstractValidator<UpdatePostRequest>
    {
        public UpdatePostRequestValidator()
        {
        }
    }
}