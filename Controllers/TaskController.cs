using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.DTO;
using TaskManager.Enums;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public TaskController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskDto task)
        {
            if (string.IsNullOrEmpty(task.Title))
            {
                return BadRequest("O título da task é obrigatório");
            }

            var newTask = new TaskItem
            {
                Title = task.Title,
                Description = task.Description,
                Status = Status.InProgress,
            };

            _dbContext.Tasks.Add(newTask);

            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTaskById), new {id = newTask.Id}, newTask);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _dbContext.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            return Ok(task);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var dbTasks = await _dbContext.Tasks.ToListAsync();
            return Ok(dbTasks);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditTask(int id, TaskItem task)
        {
            var dbTask = await _dbContext.Tasks.FindAsync(id);
            if (dbTask == null) return NotFound("Task not found");

            if (!string.IsNullOrEmpty(task.Title))
            {
                dbTask.Title = task.Title;
            }

            if (!string.IsNullOrEmpty(task.Description))
            {
                dbTask.Description = task.Description;
            }

            dbTask.Status = task.Status;

            _dbContext.Tasks.Update(dbTask);

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var dbTask = await _dbContext.Tasks.FindAsync(id);
            if (dbTask == null) return NotFound("Task not found");

            _dbContext.Tasks.Remove(dbTask);

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
