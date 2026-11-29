using Microsoft.EntityFrameworkCore;
using TaskTracker.Data;
using TaskTracker.DTOs;
using TaskTracker.Models;

namespace TaskTracker.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _dbContext;

        public TaskRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();
            return task;
        }

        public async Task<(List<TaskItem> Items, int TotalCount)> GetPagedAsync(TaskQuery query)
        {
            var tasks = _dbContext.Tasks.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                // shortcut: % и _ в поиске работают как шаблон ILIKE, экранировать при необходимости
                var pattern = $"%{query.Search.Trim()}%";
                tasks = tasks.Where(t => EF.Functions.ILike(t.Title, pattern)
                    || (t.Description != null && EF.Functions.ILike(t.Description, pattern)));
            }

            if (query.IsCompleted.HasValue)
                tasks = tasks.Where(t => t.IsCompleted == query.IsCompleted.Value);

            // Задача должна иметь все выбранные теги
            foreach (var tagId in (query.TagIds ?? []).Distinct())
                tasks = tasks.Where(t => t.Tags.Any(g => g.Id == tagId));

            var totalCount = await tasks.CountAsync();

            var sorted = (query.SortBy, query.SortDesc) switch
            {
                (TaskSortBy.DueDate, false) => tasks.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate),
                (TaskSortBy.DueDate, true) => tasks.OrderBy(t => t.DueDate == null).ThenByDescending(t => t.DueDate),
                (TaskSortBy.Title, false) => tasks.OrderBy(t => t.Title),
                (TaskSortBy.Title, true) => tasks.OrderByDescending(t => t.Title),
                (_, false) => tasks.OrderBy(t => t.CreatedAt),
                _ => tasks.OrderByDescending(t => t.CreatedAt),
            };

            // Id как последний ключ сортировки для стабильных страниц
            var items = await sorted
                .ThenBy(t => t.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(t => t.Tags)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
            => await _dbContext.Tasks
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == id);

        public async Task UpdateAsync(TaskItem task)
        {
            _dbContext.Tasks.Update(task);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(TaskItem task)
        {
            _dbContext.Tasks.Remove(task);
            await _dbContext.SaveChangesAsync();
        }
    }
}
