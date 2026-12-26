using Microsoft.EntityFrameworkCore;
using TaskHub.Api.Application.Interfaces.Repositories;
using TaskHub.Api.Domain.Entities;
using TaskHub.Api.Infrastructure.Persistence;

namespace TaskHub.Api.Infrastructure.Persistence.Repositories
{
    public class TaskRepository:ITaskRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public TaskRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            await _dbContext.Tasks.AddAsync(task);

            await _dbContext.SaveChangesAsync();

            return task;
        }

        public async Task<IReadOnlyCollection<TaskItem>> GetAllAsync()
        {
            return _dbContext.Tasks.ToList().AsReadOnly();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _dbContext.Tasks.FirstOrDefaultAsync(t=>t.Id == id);
        }

        public async Task<bool> RemoveAsync(int id)
        {
            var task = _dbContext.Tasks.FirstOrDefault(t=>t.Id == id);

            if (task == null)
                return false;

            _dbContext.Tasks.Remove(task);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task UpdateAsync(TaskItem task)
        {
            _dbContext.Tasks.Update(task);

            await _dbContext.SaveChangesAsync();
        }
    }
}
