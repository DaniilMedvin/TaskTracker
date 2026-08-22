namespace TaskTracker.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
