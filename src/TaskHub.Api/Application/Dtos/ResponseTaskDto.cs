using TaskHub.Api.Domain.Entities;
using TaskHub.Api.Domain.Enums;

namespace TaskHub.Api.Application.Dtos
{
    public class ResponseTaskDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TaskPriority Priority { get; set; }
        public bool IsComplited { get; set; }
    }
}
