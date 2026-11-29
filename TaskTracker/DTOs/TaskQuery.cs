namespace TaskTracker.DTOs
{
    public class TaskQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public bool? IsCompleted { get; set; }
        public List<int>? TagIds { get; set; }
        public TaskSortBy SortBy { get; set; } = TaskSortBy.CreatedAt;
        public bool SortDesc { get; set; } = true;
    }
}
