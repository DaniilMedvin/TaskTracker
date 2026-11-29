using TaskTracker.DTOs;
using TaskTracker.Models;

namespace TaskTracker.Mappings
{
    public static class TaskItemMappingExtensions
    {
        public static TaskResponse ToResponse(this TaskItem taskItem)
            => new TaskResponse(
                taskItem.Id,
                taskItem.Title,
                taskItem.Description,
                taskItem.DueDate,
                taskItem.IsCompleted,
                taskItem.CreatedAt,
                taskItem.Tags
                .OrderBy(tag => tag.Name)
                .Select(tag => tag.ToResponse())
                .ToList());
    }
}
