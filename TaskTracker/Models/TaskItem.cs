namespace TaskTracker.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public required bool IsCompleted { get; set; }
        public required DateTime CreatedAt { get; set; }
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}
