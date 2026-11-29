using Microsoft.EntityFrameworkCore;
using TaskTracker.Data;
using TaskTracker.Models;

namespace TaskTracker.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly AppDbContext _dbContext;

        public TagRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Tag>> GetAllAsync()
            => await _dbContext.Tags
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync();

        public async Task<Tag?> GetByIdAsync(int id)
            => await _dbContext.Tags.FirstOrDefaultAsync(t => t.Id == id);

        public async Task<List<Tag>> GetByNamesAsync(IEnumerable<string> names)
        {
            var lowered = names.Select(n => n.ToLower()).ToList();
            return await _dbContext.Tags
                .Where(t => lowered.Contains(t.Name.ToLower()))
                .ToListAsync();
        }

        public async Task<bool> NameExistsAsync(string name, int? exceptId = null)
        {
            var lowered = name.ToLower();
            return await _dbContext.Tags
                .AnyAsync(t => t.Name.ToLower() == lowered && t.Id != exceptId);
        }

        public async Task<Tag> AddAsync(Tag tag)
        {
            _dbContext.Tags.Add(tag);
            await _dbContext.SaveChangesAsync();
            return tag;
        }

        public async Task UpdateAsync(Tag tag)
        {
            _dbContext.Tags.Update(tag);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Tag tag)
        {
            _dbContext.Tags.Remove(tag);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteOrphansAsync(IEnumerable<int> tagIds)
        {
            var ids = tagIds.ToList();
            if (ids.Count == 0) return;
            await _dbContext.Tags
                .Where(t => ids.Contains(t.Id) && !t.Tasks.Any())
                .ExecuteDeleteAsync();
        }
    }
}
