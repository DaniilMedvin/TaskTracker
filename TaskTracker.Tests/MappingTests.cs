using TaskTracker.DTOs;
using TaskTracker.Mappings;
using TaskTracker.Models;

namespace TaskTracker.Tests
{
    public class MappingTests
    {
        [Fact]
        public void ToResponse_SortsTagsByName()
        {
            var task = new TaskItem
            {
                Id = 1,
                Title = "Т",
                CreatedAt = DateTime.UtcNow,
                Tags = [new Tag { Id = 2, Name = "b" }, new Tag { Id = 1, Name = "a" }]
            };

            var response = task.ToResponse();

            Assert.Equal(["a", "b"], response.Tags.Select(t => t.Name));
        }

        [Theory]
        [InlineData(0, 10, 0)]
        [InlineData(10, 10, 1)]
        [InlineData(11, 10, 2)]
        public void PagedResponse_TotalPages_RoundsUp(int total, int pageSize, int expected)
            => Assert.Equal(expected, new PagedResponse<int>([], 1, pageSize, total).TotalPages);
    }
}
