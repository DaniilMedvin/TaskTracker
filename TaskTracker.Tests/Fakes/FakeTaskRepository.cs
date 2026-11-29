using TaskTracker.DTOs;
using TaskTracker.Models;
using TaskTracker.Repositories;

namespace TaskTracker.Tests.Fakes
{
    public class FakeTaskRepository : ITaskRepository
    {
        public List<TaskItem> Tasks { get; } = [];

        public Task<(List<TaskItem> Items, int TotalCount)> GetPagedAsync(TaskQuery query)
            => Task.FromResult((Tasks.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToList(), Tasks.Count));

        public Task<TaskItem?> GetByIdAsync(int id) => Task.FromResult(Tasks.FirstOrDefault(t => t.Id == id));

        public Task<TaskItem> AddAsync(TaskItem task)
        {
            task.Id = Tasks.Count + 1;
            Tasks.Add(task);
            return Task.FromResult(task);
        }

        public Task UpdateAsync(TaskItem task) => Task.CompletedTask;

        public Task DeleteAsync(TaskItem task)
        {
            Tasks.Remove(task);
            return Task.CompletedTask;
        }
    }
}
