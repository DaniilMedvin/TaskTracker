using TaskTracker.DTOs;
using TaskTracker.Models;
using TaskTracker.Services;
using TaskTracker.Tests.Fakes;

namespace TaskTracker.Tests
{
    public class TaskServiceTests
    {
        private readonly FakeTaskRepository _tasks = new();
        private readonly FakeTagRepository _tags = new();
        private readonly TaskService _service;

        public TaskServiceTests()
        {
            _service = new TaskService(_tasks, _tags);
        }

        private TaskItem SeedTask(params Tag[] tags)
        {
            var task = new TaskItem { Id = 1, Title = "Задача", CreatedAt = DateTime.UtcNow, Tags = tags.ToList() };
            _tasks.Tasks.Add(task);
            return task;
        }

        [Fact]
        public async Task Create_ReusesExistingTag_IgnoringCaseAndSpaces()
        {
            var existing = new Tag { Id = 7, Name = "Работа" };
            _tags.Tags.Add(existing);

            var result = await _service.CreateAsync(new CreateTaskRequest("Т", null, null, ["  работа "]));

            var tag = Assert.Single(result.Tags);
            Assert.Equal(7, tag.Id);
            Assert.Equal("Работа", tag.Name);
        }

        [Fact]
        public async Task Create_CreatesMissingTag_Trimmed()
        {
            await _service.CreateAsync(new CreateTaskRequest("Т", null, null, ["  дом "]));

            var tag = Assert.Single(_tasks.Tasks[0].Tags);
            Assert.Equal("дом", tag.Name);
            Assert.Equal(0, tag.Id);
        }

        [Fact]
        public async Task Create_NullTags_GivesEmptyList()
        {
            var result = await _service.CreateAsync(new CreateTaskRequest("Т", null, null, null));

            Assert.Empty(result.Tags);
            Assert.False(result.IsCompleted);
        }

        [Fact]
        public async Task Update_UnknownId_ReturnsFalse()
        {
            var ok = await _service.UpdateAsync(42, new UpdateTaskRequest("Т", null, null, false, null));

            Assert.False(ok);
        }

        [Fact]
        public async Task Update_ReplacesTags_AndCleansOnlyRemovedOnes()
        {
            var keep = new Tag { Id = 1, Name = "оставить" };
            var drop = new Tag { Id = 2, Name = "убрать" };
            _tags.Tags.AddRange([keep, drop]);
            var task = SeedTask(keep, drop);

            await _service.UpdateAsync(task.Id, new UpdateTaskRequest("Новое", null, null, true, ["оставить", "новый"]));

            Assert.Equal(["новый", "оставить"], task.Tags.Select(t => t.Name).Order());
            Assert.Equal([2], _tags.OrphanCleanupIds);
            Assert.True(task.IsCompleted);
        }

        [Fact]
        public async Task Update_NullTags_RemovesAll()
        {
            var tag = new Tag { Id = 3, Name = "t" };
            _tags.Tags.Add(tag);
            var task = SeedTask(tag);

            await _service.UpdateAsync(task.Id, new UpdateTaskRequest("Т", null, null, false, null));

            Assert.Empty(task.Tags);
            Assert.Equal([3], _tags.OrphanCleanupIds);
        }

        [Fact]
        public async Task Delete_CleansTagsOfDeletedTask()
        {
            var task = SeedTask(new Tag { Id = 5, Name = "a" }, new Tag { Id = 6, Name = "b" });

            var ok = await _service.DeleteAsync(task.Id);

            Assert.True(ok);
            Assert.Empty(_tasks.Tasks);
            Assert.Equal([5, 6], _tags.OrphanCleanupIds);
        }

        [Fact]
        public async Task Complete_IsIdempotent()
        {
            var task = SeedTask();

            Assert.True(await _service.CompleteAsync(task.Id));
            Assert.True(await _service.CompleteAsync(task.Id));
            Assert.True(task.IsCompleted);
        }

        [Fact]
        public async Task GetPaged_ReturnsTotalsFromRepository()
        {
            for (var i = 0; i < 5; i++)
                await _service.CreateAsync(new CreateTaskRequest($"Т{i}", null, null, null));

            var page = await _service.GetPagedAsync(new TaskQuery { Page = 2, PageSize = 2 });

            Assert.Equal(2, page.Items.Count);
            Assert.Equal(5, page.TotalCount);
            Assert.Equal(3, page.TotalPages);
        }
    }
}
