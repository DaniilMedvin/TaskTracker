namespace TaskTracker.DTOs
{
    public record UpdateTaskRequest(string Title, string? Description, DateTime? DueTime, bool IsComplete);
}
