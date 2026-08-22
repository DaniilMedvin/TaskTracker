using Microsoft.AspNetCore.Mvc;
using TaskTracker.DTOs;
using TaskTracker.Services;

namespace TaskTracker.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskResponse>>> GetAll()
        {
            var allTasks = await _taskService.GetAllAsync();
            return Ok(allTasks);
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
    }
}
