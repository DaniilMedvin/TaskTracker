using TaskTracker.DTOs;

namespace TaskTracker.Services
{
    public interface ITaskService
    {
        Task<PagedResponse<TaskResponse>> GetPagedAsync(TaskQuery query);
        Task<TaskResponse?> GetByIdAsync(int id);
        Task<TaskResponse> CreateAsync(CreateTaskRequest request);
        Task<bool> UpdateAsync(int id, UpdateTaskRequest request);
        Task<bool> CompleteAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
