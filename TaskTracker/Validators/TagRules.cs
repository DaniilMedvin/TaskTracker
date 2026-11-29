using FluentValidation;

namespace TaskTracker.Validators
{
    public static class TagRules
    {
        public const int MaxNameLength = 50;

        public static string Normalize(string name) => name.Trim();

        public static IRuleBuilderOptions<T, string> ValidTagName<T>(this IRuleBuilder<T, string> rule)
            => rule.NotEmpty().Must(n => n is null || Normalize(n).Length <= MaxNameLength)
                .WithMessage($"Имя тега не длиннее {MaxNameLength} символов");

        public static IRuleBuilderOptions<T, List<string>?> NoDuplicateTags<T>(this IRuleBuilder<T, List<string>?> rule)
            => rule.Must(tags => tags is null
                    || tags.Select(t => t?.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == tags.Count)
                .WithMessage("Теги не должны повторяться");
    }
}
