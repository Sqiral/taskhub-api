using TaskHub.Api.Domain.Enums;

namespace TaskHub.Api.Domain.Dtos
{
    public class ResponseTaskDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Discription { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsComplited { get; set; }
    }
}
