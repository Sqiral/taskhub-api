using TaskHub.Api.Domain.Enums;

namespace TaskHub.Api.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string? Title { get; set; } 
        public string? Description { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsComplited { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
