using Microsoft.AspNetCore.Mvc;
using System.Collections.ObjectModel;
using TaskHub.Api.Application.Interfaces.Services;
using TaskHub.Api.Domain.Entities;
using TaskHub.Api.Application.Dtos;

namespace TaskHub.Api.Controllers
{
    [ApiController]
    public class TasksController : Controller
    {
        private readonly ITaskService _service;

        public TasksController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet("tasks")]
        public async Task<ActionResult<ReadOnlyCollection<TaskItem>>> GetAllAsync()
        {
            var task = await _service.GetAllAsync();

            return Ok(task);
        }

        [HttpGet("tasks/{id}")]
        public async Task<ActionResult<TaskItem>> GetByIdAsync([FromRoute] int id)
        {
            var task = await _service.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost("tasks")]
        public async Task<ActionResult> AddAsync([FromBody] RequestTaskDto task)
        {
            var createdTask = await _service.AddAsync(task);

            return Created($"tasks/{createdTask.Id}", createdTask);
        }

        [HttpDelete("tasks/{id}")]
        public async Task<ActionResult> RemoveAsync([FromRoute] int id)
        {
            if(!await _service.RemoveAsync(id))
                return NotFound();

            return NoContent();
        }

        [HttpPut("tasks/{id}")]
        public async Task<ActionResult> UpdateAsync([FromRoute] int id, [FromBody] UpdateTaskDto task)
        {
            var updated = await _service.UpdateAsync(id, task);

            return updated ? NoContent() : NotFound();
        }

    }
}
