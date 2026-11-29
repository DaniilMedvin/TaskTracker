using TaskTracker.DTOs;
using TaskTracker.Mappings;
using TaskTracker.Models;
using TaskTracker.Repositories;
using TaskTracker.Validators;

namespace TaskTracker.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly ITagRepository _tagRepository;

        public TaskService(ITaskRepository taskRepository, ITagRepository tagRepository)
        {
            _taskRepository = taskRepository;
            _tagRepository = tagRepository;
        }

        public async Task<TaskResponse> CreateAsync(CreateTaskRequest request)
        {
            var newTask = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                DueDate = request.DueDate,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                Tags = await ResolveTagsAsync(request.Tags),
            };
            var addedTask = await _taskRepository.AddAsync(newTask);
            return addedTask.ToResponse();
        }

        public async Task<PagedResponse<TaskResponse>> GetPagedAsync(TaskQuery query)
        {
            var (tasks, totalCount) = await _taskRepository.GetPagedAsync(query);
            return new PagedResponse<TaskResponse>(
                tasks.Select(t => t.ToResponse()).ToList(),
                query.Page,
                query.PageSize,
                totalCount);
        }

        public async Task<TaskResponse?> GetByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return null;
            return task.ToResponse();
        }

        public async Task<bool> CompleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return false;
            task.IsCompleted = true;
            await _taskRepository.UpdateAsync(task);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return false;
            var touchedTagIds = task.Tags.Select(t => t.Id).ToList();
            await _taskRepository.DeleteAsync(task);
            await _tagRepository.DeleteOrphansAsync(touchedTagIds);
            return true;
        }

        public async Task<bool> UpdateAsync(int id, UpdateTaskRequest request)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return false;

            var oldTagIds = task.Tags.Select(t => t.Id).ToList();
            var newTags = await ResolveTagsAsync(request.Tags);

            task.Title = request.Title;
            task.Description = request.Description;
            task.DueDate = request.DueDate;
            task.IsCompleted = request.IsCompleted;
            task.Tags.Clear();
            foreach (var tag in newTags)
                task.Tags.Add(tag);

            await _taskRepository.UpdateAsync(task);

            var removedTagIds = oldTagIds.Except(newTags.Select(t => t.Id));
            await _tagRepository.DeleteOrphansAsync(removedTagIds);
            return true;
        }

        // Существующие теги ищутся без учёта регистра, недостающие создаются
        private async Task<List<Tag>> ResolveTagsAsync(List<string>? names)
        {
            var normalized = (names ?? [])
                .Select(TagRules.Normalize)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (normalized.Count == 0) return [];

            var existing = await _tagRepository.GetByNamesAsync(normalized);
            var created = normalized
                .Where(n => !existing.Any(e => string.Equals(e.Name, n, StringComparison.OrdinalIgnoreCase)))
                .Select(n => new Tag { Name = n });

            return [.. existing, .. created];
        }
    }
}
