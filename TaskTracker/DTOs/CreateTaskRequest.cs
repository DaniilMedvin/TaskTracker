namespace TaskTracker.DTOs
{
    public record CreateTaskRequest(string Title, string? Description, DateTime? DueDate, List<string>? Tags);
}
