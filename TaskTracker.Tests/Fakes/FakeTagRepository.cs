using TaskTracker.Models;
using TaskTracker.Repositories;

namespace TaskTracker.Tests.Fakes
{
    public class FakeTagRepository : ITagRepository
    {
        public List<Tag> Tags { get; } = [];
        public List<int> OrphanCleanupIds { get; } = [];

        public Task<List<Tag>> GetAllAsync() => Task.FromResult(Tags.OrderBy(t => t.Name).ToList());

        public Task<Tag?> GetByIdAsync(int id) => Task.FromResult(Tags.FirstOrDefault(t => t.Id == id));

        public Task<List<Tag>> GetByNamesAsync(IEnumerable<string> names)
            => Task.FromResult(Tags
                .Where(t => names.Contains(t.Name, StringComparer.OrdinalIgnoreCase))
                .ToList());

        public Task<bool> NameExistsAsync(string name, int? exceptId = null)
            => Task.FromResult(Tags.Any(t =>
                string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase) && t.Id != exceptId));

        public Task<Tag> AddAsync(Tag tag)
        {
            tag.Id = Tags.Count == 0 ? 1 : Tags.Max(t => t.Id) + 1;
            Tags.Add(tag);
            return Task.FromResult(tag);
        }

        public Task UpdateAsync(Tag tag) => Task.CompletedTask;

        public Task DeleteAsync(Tag tag)
        {
            Tags.Remove(tag);
            return Task.CompletedTask;
        }

        public Task DeleteOrphansAsync(IEnumerable<int> tagIds)
        {
            OrphanCleanupIds.AddRange(tagIds);
            return Task.CompletedTask;
        }
    }
}
