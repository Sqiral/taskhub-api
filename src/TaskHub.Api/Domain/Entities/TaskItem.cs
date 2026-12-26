using TaskHub.Api.Domain.Enums;
using TaskHub.Api.Domain.Dtos;

namespace TaskHub.Api.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Discription { get; set; } = string.Empty;
        public TaskPriority Priority { get; set; }
        public bool IsComplited { get; set; }
    }
}
