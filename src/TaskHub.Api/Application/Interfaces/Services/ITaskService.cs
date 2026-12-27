using TaskHub.Api.Domain.Entities;
using TaskHub.Api.Application.Dtos;

namespace TaskHub.Api.Application.Interfaces.Services
{
    public interface ITaskService
    {
        Task<IReadOnlyCollection<ResponseTaskDto>> GetAllAsync();
        Task<ResponseTaskDto?> GetByIdAsync(int id);
        Task<ResponseTaskDto> AddAsync(RequestTaskDto task);
        Task<bool> RemoveAsync(int id);
        Task<bool> UpdateAsync(int id, UpdateTaskDto task);
    }
}
