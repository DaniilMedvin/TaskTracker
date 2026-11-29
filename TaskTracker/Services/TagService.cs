using TaskTracker.DTOs;
using TaskTracker.Mappings;
using TaskTracker.Models;
using TaskTracker.Repositories;
using TaskTracker.Validators;

namespace TaskTracker.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<List<TagResponse>> GetAllAsync()
        {
            var tags = await _tagRepository.GetAllAsync();
            return tags.Select(t => t.ToResponse()).ToList();
        }

        public async Task<TagResponse?> GetByIdAsync(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            return tag?.ToResponse();
        }

        // null, если тег с таким именем уже есть
        public async Task<TagResponse?> CreateAsync(CreateTagRequest request)
        {
            var name = TagRules.Normalize(request.Name);
            if (await _tagRepository.NameExistsAsync(name)) return null;
            var tag = await _tagRepository.AddAsync(new Tag { Name = name });
            return tag.ToResponse();
        }

        public async Task<TagOperationResult> UpdateAsync(int id, UpdateTagRequest request)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            if (tag == null) return TagOperationResult.NotFound;

            var name = TagRules.Normalize(request.Name);
            if (await _tagRepository.NameExistsAsync(name, exceptId: id)) return TagOperationResult.NameTaken;

            tag.Name = name;
            await _tagRepository.UpdateAsync(tag);
            return TagOperationResult.Success;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id);
            if (tag == null) return false;
            await _tagRepository.DeleteAsync(tag);
            return true;
        }
    }
}
