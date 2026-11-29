using Microsoft.AspNetCore.Mvc;
using TaskTracker.DTOs;
using TaskTracker.Filters;
using TaskTracker.Services;

namespace TaskTracker.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [ValidateModel]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResponse<TaskResponse>>> GetPaged([FromQuery] TaskQuery query)
        {
            var page = await _taskService.GetPagedAsync(query);
            return Ok(page);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TaskResponse>> GetById([FromRoute] int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskResponse>> Create([FromBody] CreateTaskRequest request)
        {
            var created = await _taskService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateTaskRequest request)
        {
            bool result = await _taskService.UpdateAsync(id, request);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> Complete([FromRoute] int id)
        {
            bool result = await _taskService.CompleteAsync(id);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            bool result = await _taskService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
