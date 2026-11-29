using TaskTracker.DTOs;
using TaskTracker.Models;

namespace TaskTracker.Repositories
{
    public interface ITaskRepository
    {
        Task<(List<TaskItem> Items, int TotalCount)> GetPagedAsync(TaskQuery query);
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(TaskItem task);
    }
}
