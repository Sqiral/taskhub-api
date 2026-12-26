using TaskHub.Api.Domain.Entities;

namespace TaskHub.Api.Application.Interfaces.Repositories
{
    public interface ITaskRepository: IReadOnlyTaskRepository
    {
        Task<TaskItem> AddAsync(TaskItem task);
        Task<bool> RemoveAsync(int id);
        Task UpdateAsync(TaskItem task);
    }
}
