using Blog.Api.Requests.Categories;
using FluentValidation;

namespace Blog.Api.Validation.Categories
{
    public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
    {
        public UpdateCategoryRequestValidator()
        {
        }
    }
}