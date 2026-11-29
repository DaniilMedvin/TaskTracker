using FluentValidation;
using TaskTracker.DTOs;

namespace TaskTracker.Validators
{
    public class UpdateTagRequestValidator : AbstractValidator<UpdateTagRequest>
    {
        public UpdateTagRequestValidator()
        {
            RuleFor(x => x.Name).ValidTagName();
        }
    }
}
