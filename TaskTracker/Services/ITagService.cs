using TaskTracker.DTOs;

namespace TaskTracker.Services
{
    public interface ITagService
    {
        Task<List<TagResponse>> GetAllAsync();
        Task<TagResponse?> GetByIdAsync(int id);
        Task<TagResponse?> CreateAsync(CreateTagRequest request);
        Task<TagOperationResult> UpdateAsync(int id, UpdateTagRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
