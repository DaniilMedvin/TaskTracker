using FluentValidation.TestHelper;
using TaskTracker.DTOs;
using TaskTracker.Validators;

namespace TaskTracker.Tests
{
    public class ValidatorTests
    {
        private readonly CreateTaskRequestValidator _create = new();
        private readonly TaskQueryValidator _query = new();

        private static CreateTaskRequest WithTags(List<string>? tags) => new("Задача", null, null, tags);

        [Fact]
        public void Tags_Null_IsValid()
            => _create.TestValidate(WithTags(null)).ShouldNotHaveAnyValidationErrors();

        [Theory]
        [InlineData("работа", "Работа")]
        [InlineData("работа", " работа ")]
        public void Tags_Duplicates_AreRejected(string a, string b)
            => _create.TestValidate(WithTags([a, b])).ShouldHaveValidationErrorFor(x => x.Tags);

        [Fact]
        public void Tags_NullElement_GivesErrorNotException()
            => _create.TestValidate(WithTags(["a", null!])).ShouldHaveValidationErrorFor("Tags[1]");

        [Fact]
        public void Tags_Whitespace_IsRejected()
            => _create.TestValidate(WithTags(["   "])).ShouldHaveValidationErrorFor("Tags[0]");

        [Fact]
        public void Tags_LengthCountedAfterTrim()
        {
            var fifty = new string('a', 50);
            _create.TestValidate(WithTags([$" {fifty} "])).ShouldNotHaveAnyValidationErrors();
            _create.TestValidate(WithTags([fifty + "a"])).ShouldHaveValidationErrorFor("Tags[0]");
        }

        [Fact]
        public void Title_Empty_IsRejected()
            => _create.TestValidate(new CreateTaskRequest("", null, null, null)).ShouldHaveValidationErrorFor(x => x.Title);

        [Theory]
        [InlineData(0, 10)]
        [InlineData(1, 0)]
        [InlineData(1, 101)]
        public void Query_OutOfRangePaging_IsRejected(int page, int pageSize)
            => Assert.False(_query.TestValidate(new TaskQuery { Page = page, PageSize = pageSize }).IsValid);

        [Fact]
        public void Query_Defaults_AreValid()
            => _query.TestValidate(new TaskQuery()).ShouldNotHaveAnyValidationErrors();
    }
}
