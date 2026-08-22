using TaskTracker.DTOs;

namespace TaskTracker.Services
{
    public interface ITaskService
    {
        Task<List<TaskResponse>> GetAllAsync();
        Task<TaskResponse?> GetByIdAsync(int id);
        Task<TaskResponse> CreateAsync(CreateTaskRequest request);
    }
}
