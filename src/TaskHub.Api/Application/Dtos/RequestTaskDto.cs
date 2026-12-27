using TaskHub.Api.Domain.Enums;

namespace TaskHub.Api.Application.Dtos
{
    public class RequestTaskDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsComplited { get; set; } = false;
    }
}
