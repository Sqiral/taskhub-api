using TaskHub.Api.Domain.Entities;

namespace TaskHub.Api.Application.Interfaces.Repositories
{
    public interface IReadOnlyTaskRepository
    {
        Task<IReadOnlyCollection<TaskItem>> GetAllAsync();
        Task<TaskItem?> GetByIdAsync(int id);
    }
}
