using TaskTracker.DTOs;
using TaskTracker.Mappings;
using TaskTracker.Models;
using TaskTracker.Repositories;

namespace TaskTracker.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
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
            };
            var addedTask = await _taskRepository.AddAsync(newTask);
            return addedTask.ToResponse();
        }

        public async Task<List<TaskResponse>> GetAllAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return tasks.Select(t => t.ToResponse()).ToList();
        }

        public async Task<TaskResponse?> GetByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return null;
            return task.ToResponse();
        }
    }
}
