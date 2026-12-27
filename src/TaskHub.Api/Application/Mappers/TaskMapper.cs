using TaskHub.Api.Application.Dtos;
using TaskHub.Api.Domain.Entities;
using TaskHub.Api.Domain.Enums;

namespace TaskHub.Api.Application.Mappers
{
    public static class TaskMapper
    {
        public static ResponseTaskDto FromEntity(TaskItem task)
        {
            return new ResponseTaskDto()
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                IsComplited = task.IsComplited,
            };
        }


        public static TaskItem ToEntity(RequestTaskDto taskDto)
        {
            return new TaskItem
            {
                Title = taskDto.Title,
                Description = taskDto.Description,
                Priority = taskDto.Priority,
                IsComplited = taskDto.IsComplited,
                CreatedAt = DateTime.UtcNow
            };
        }

        public static void UpdateEntity(UpdateTaskDto taskDto, TaskItem task)
        {
            task.Title = taskDto.Title;
            task.Description = taskDto.Description;
            task.Priority = taskDto.Priority;
            task.IsComplited = taskDto.IsComplited;
        }
    }
}
