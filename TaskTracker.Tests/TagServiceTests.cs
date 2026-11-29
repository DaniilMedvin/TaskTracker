using TaskTracker.DTOs;
using TaskTracker.Models;
using TaskTracker.Services;
using TaskTracker.Tests.Fakes;

namespace TaskTracker.Tests
{
    public class TagServiceTests
    {
        private readonly FakeTagRepository _tags = new();
        private readonly TagService _service;

        public TagServiceTests()
        {
            _service = new TagService(_tags);
            _tags.Tags.Add(new Tag { Id = 1, Name = "Работа" });
        }

        [Fact]
        public async Task Create_ExistingNameInOtherCase_ReturnsNull()
        {
            Assert.Null(await _service.CreateAsync(new CreateTagRequest(" работа ")));
        }

        [Fact]
        public async Task Create_NewName_StoresTrimmed()
        {
            var created = await _service.CreateAsync(new CreateTagRequest("  дом "));

            Assert.NotNull(created);
            Assert.Equal("дом", created.Name);
        }

        [Fact]
        public async Task Update_UnknownId_NotFound()
        {
            Assert.Equal(TagOperationResult.NotFound, await _service.UpdateAsync(99, new UpdateTagRequest("x")));
        }

        [Fact]
        public async Task Update_NameOfAnotherTag_NameTaken()
        {
            _tags.Tags.Add(new Tag { Id = 2, Name = "дом" });

            Assert.Equal(TagOperationResult.NameTaken, await _service.UpdateAsync(2, new UpdateTagRequest("РАБОТА")));
        }

        [Fact]
        public async Task Update_ChangeCaseOfOwnName_Succeeds()
        {
            var result = await _service.UpdateAsync(1, new UpdateTagRequest("работа"));

            Assert.Equal(TagOperationResult.Success, result);
            Assert.Equal("работа", _tags.Tags[0].Name);
        }

        [Fact]
        public async Task Delete_UnknownId_ReturnsFalse()
        {
            Assert.False(await _service.DeleteAsync(99));
        }
    }
}
