using FluentValidation;
using TaskHub.Api.Application.Dtos;
using TaskHub.Api.Application.Interfaces.Repositories;
using TaskHub.Api.Application.Interfaces.Services;
using TaskHub.Api.Application.Mappers;

namespace TaskHub.Api.Application.Services
{
    public sealed class TaskService : ITaskService
    {   
        private readonly ITaskRepository _repository;
        private readonly IValidator<RequestTaskDto> _requestDtoValidator;
        private readonly IValidator<UpdateTaskDto> _updateDtoValidator;

        public TaskService(ITaskRepository repository, IValidator<RequestTaskDto> requestValidator, IValidator<UpdateTaskDto> updateValidator)
        {
            _repository = repository;
            _requestDtoValidator = requestValidator;
            _updateDtoValidator = updateValidator;
        }

        public async Task<ResponseTaskDto> AddAsync(RequestTaskDto task)
        {
            var validationResult = await _requestDtoValidator.ValidateAsync(task);
            if (!validationResult.IsValid)
                throw new ValidationException(string.Join("\n",validationResult.Errors));

            var newTask = TaskMapper.ToEntity(task);

            return TaskMapper.FromEntity(await _repository.AddAsync(newTask));
        }

        public async Task<IReadOnlyCollection<ResponseTaskDto>> GetAllAsync()
        {
            return (await _repository.GetAllAsync())
                .Select(t=>TaskMapper.FromEntity(t))
                .ToList()
                .AsReadOnly();
        }

        public async Task<ResponseTaskDto?> GetByIdAsync(int id) 
        {
            var task = await _repository.GetByIdAsync(id);

            return task is null ? null : TaskMapper.FromEntity(task);
        }

        public async Task<bool> RemoveAsync(int id)
        {
            return await _repository.RemoveAsync(id);
        }

        public async Task<bool> UpdateAsync(int id, UpdateTaskDto task)
        {
            var updatingTask = await _repository.GetByIdAsync(id);
            if (updatingTask is null)
                return false;

            var validationResult = await _updateDtoValidator.ValidateAsync(task);

            if (!validationResult.IsValid)
                throw new ValidationException(string.Join("\n", validationResult.Errors));

            TaskMapper.UpdateEntity(task, updatingTask);
        
            await _repository.UpdateAsync(updatingTask);

            return true;
        }
    }
}
