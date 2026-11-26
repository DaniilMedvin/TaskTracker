namespace TaskTracker.DTOs
{
    public record TaskResponse(int Id, string Title, string? Description, DateTime? DueDate, bool IsCompleted, DateTime CreatedAt, List<TagResponse> Tags);
}
