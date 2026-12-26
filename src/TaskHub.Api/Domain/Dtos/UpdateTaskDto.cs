using TaskHub.Api.Domain.Enums;

namespace TaskHub.Api.Domain.Dtos
{
    public class UpdateTaskDto
    {
        public string? Title { get; set; }
        public string? Discription { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsComplited { get; set; }
    }
}
