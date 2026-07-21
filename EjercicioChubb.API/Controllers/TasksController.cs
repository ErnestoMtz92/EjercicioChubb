using EjercicioChubb.API.Data;
using EjercicioChubb.API.DTOs;
using EjercicioChubb.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EjercicioChubb.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks(byte? priority,byte? status,int? userId,DateTime? startDate,DateTime? endDate, int page = 1, int pageSize = 20)
        {
            if (page < 1)
                page = 1;

            if (pageSize < 1)
                pageSize = 20;

            var query = _context.Tasks
                        .Include(t => t.User)
                        .AsQueryable();

            if (priority.HasValue)
            {
                query = query.Where(t => t.Priority == priority.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            if (userId.HasValue)
            {
                query = query.Where(t => t.UserId == userId.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(t => t.DueDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(t => t.DueDate <= endDate.Value);
            }

            var tasks = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _context.Tasks
                                     .Include(t => t.User)
                                     .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest("el titulo es obligatorio");
            }
            if (dto.DueDate.Date < DateTime.Today)
            {
                return BadRequest("la fecha limite no puede ser menor a hoy");
            }
            if (!string.IsNullOrEmpty(dto.Description) &&dto.Description.Length > 500)
            {
                return BadRequest("la descripción no puede exceder los 500 caracteres");
            }

            var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId);

            if (!userExists)
                return BadRequest("el usuario no existe");

            
            var exists = await _context.Tasks.AnyAsync(t =>
                t.UserId == dto.UserId &&
                t.Title == dto.Title);

            if (exists)
                return BadRequest("ya existe una tarea con ese nombre para el usuario");

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                UserId = dto.UserId,
                Status = 1,
                CreatedDate = DateTime.Now
            };

            _context.Tasks.Add(task);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTaskById), new { id = task.TaskId }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto dto)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Priority = dto.Priority;
            task.DueDate = dto.DueDate;
            task.Status = dto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            var audits = await _context.TaskAudits
                                       .Where(a => a.TaskId == id)
                                       .ToListAsync();

            _context.TaskAudits.RemoveRange(audits);

            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("pending-tasks")]
        public async Task<IActionResult> GetPendingTasks()
        {
            var report = await _context.PendingTasksReport
                                       .FromSqlRaw("EXEC sp_GetPendingTasks")
                                       .ToListAsync();

            return Ok(report);
        }
    }
}