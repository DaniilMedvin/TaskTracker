using TaskTracker.Models;

namespace TaskTracker.Repositories
{
    public interface ITagRepository
    {
        Task<List<Tag>> GetAllAsync();
        Task<Tag?> GetByIdAsync(int id);
        Task<List<Tag>> GetByNamesAsync(IEnumerable<string> names);
        Task<bool> NameExistsAsync(string name, int? exceptId = null);
        Task<Tag> AddAsync(Tag tag);
        Task UpdateAsync(Tag tag);
        Task DeleteAsync(Tag tag);
        Task DeleteOrphansAsync(IEnumerable<int> tagIds);
    }
}
