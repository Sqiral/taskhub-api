using TaskHub.Api.Domain.Entities;

namespace TaskHub.Api.Application.Interfaces.Services
{
    public interface ITaskService
    {
        Task<IReadOnlyCollection<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> AddAsync(TaskItem task);
        Task<bool> RemoveAsync(int id);
        Task UpdateAsync(TaskItem task);
    }
}
