using TaskHub.Api.Application.Interfaces.Services;
using TaskHub.Api.Domain.Entities;
using TaskHub.Api.Application.Interfaces.Repositories;

namespace TaskHub.Api.Application.Services
{
    public class TaskService : ITaskService
    {   
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            return await _repository.AddAsync(task);
        }

        public async Task<IReadOnlyCollection<TaskItem>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> RemoveAsync(int id)
        {
            return await _repository.RemoveAsync(id);
        }

        public async Task UpdateAsync(TaskItem task)
        {
            await _repository.UpdateAsync(task);
        }
    }
}
