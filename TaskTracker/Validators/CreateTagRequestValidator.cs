using FluentValidation;
using TaskTracker.DTOs;

namespace TaskTracker.Validators
{
    public class CreateTagRequestValidator : AbstractValidator<CreateTagRequest>
    {
        public CreateTagRequestValidator()
        {
            RuleFor(x => x.Name).ValidTagName();
        }
    }
}
