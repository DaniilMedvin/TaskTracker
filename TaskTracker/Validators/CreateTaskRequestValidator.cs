using FluentValidation;
using TaskTracker.DTOs;

namespace TaskTracker.Validators
{
    public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
    {
        public CreateTaskRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(400);
            RuleForEach(x => x.Tags).ValidTagName();
            RuleFor(x => x.Tags).NoDuplicateTags();
        }
    }
}
