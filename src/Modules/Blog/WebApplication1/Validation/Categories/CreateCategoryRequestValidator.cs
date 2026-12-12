using Blog.Api.Requests.Categories;
using FluentValidation;

namespace Blog.Api.Validation.Categories
{
    public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
    {
        public CreateCategoryRequestValidator()
        {
        }
    }
}