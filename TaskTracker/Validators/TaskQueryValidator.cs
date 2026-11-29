using FluentValidation;
using TaskTracker.DTOs;

namespace TaskTracker.Validators
{
    public class TaskQueryValidator : AbstractValidator<TaskQuery>
    {
        public const int MaxPageSize = 100;

        public TaskQueryValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, MaxPageSize);
            RuleFor(x => x.Search).MaximumLength(200);
            RuleFor(x => x.SortBy).IsInEnum();
        }
    }
}
