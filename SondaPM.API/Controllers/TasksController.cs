using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SondaPM.API.Data;
using SondaPM.API.Models;

namespace SondaPM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;
    public TasksController(AppDbContext db) => _db = db;

    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetByProject(int projectId, [FromQuery] string? status, [FromQuery] string? priority)
    {
        var query = _db.Tasks
            .Include(t => t.AssignedUser)
            .Include(t => t.Sprint)
            .Where(t => t.ProjectId == projectId);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrEmpty(priority))
            query = query.Where(t => t.Priority == priority);

        var tasks = await query
            .OrderByDescending(t => t.Priority == "Critical")
            .ThenByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.TaskId,
                t.Code,
                t.Title,
                t.Type,
                t.Status,
                t.Priority,
                t.StoryPoints,
                t.DueDate,
                t.EstimatedHours,
                t.ActualHours,
                AssignedTo = t.AssignedUser != null ? t.AssignedUser.FullName : null,
                SprintName = t.Sprint != null ? t.Sprint.Name : null,
                t.CreatedAt
            })
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _db.Tasks
            .Include(t => t.AssignedUser)
            .Include(t => t.Creator)
            .Include(t => t.Sprint)
            .Include(t => t.Comments)
                .ThenInclude(c => c.User)
            .Include(t => t.SubTasks)
            .FirstOrDefaultAsync(t => t.TaskId == id);

        if (task == null) return NotFound(new { message = "Tarea no encontrada" });
        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var count = await _db.Tasks.CountAsync(t => t.ProjectId == request.ProjectId) + 1;
        var task = new Models.Task
        {
            ProjectId = request.ProjectId,
            SprintId = request.SprintId,
            Code = $"TASK-{count:D3}",
            Title = request.Title,
            Description = request.Description,
            Type = request.Type ?? "Task",
            Priority = request.Priority ?? "Medium",
            AssignedTo = request.AssignedTo,
            DueDate = request.DueDate,
            EstimatedHours = request.EstimatedHours,
            StoryPoints = request.StoryPoints,
            CreatedBy = userId
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        // Notificar si se asigna a alguien
        if (request.AssignedTo.HasValue && request.AssignedTo != userId)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = request.AssignedTo.Value,
                Title = "Nueva tarea asignada",
                Message = $"Se te asignó: {task.Title}",
                Type = "TaskAssigned",
                ReferenceId = task.TaskId,
                ReferenceType = "Task"
            });
            await _db.SaveChangesAsync();
        }

        return CreatedAtAction(nameof(GetById), new { id = task.TaskId }, new { task.TaskId, task.Code });
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusRequest request)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;
        if (request.Status == "Done") task.CompletedAt = DateTime.UtcNow;
        if (request.ActualHours.HasValue) task.ActualHours = request.ActualHours;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Estado actualizado", status = request.Status });
    }

    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(int id, [FromBody] AddCommentRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var comment = new TaskComment
        {
            TaskId = id,
            UserId = userId,
            Content = request.Content
        };

        _db.TaskComments.Add(comment);
        await _db.SaveChangesAsync();

        return Ok(new { comment.CommentId, comment.Content, comment.CreatedAt });
    }
}

public record CreateTaskRequest(
    int ProjectId, int? SprintId, string Title, string? Description,
    string? Type, string? Priority, int? AssignedTo,
    DateOnly? DueDate, decimal? EstimatedHours, int? StoryPoints);

public record UpdateTaskStatusRequest(string Status, decimal? ActualHours);
public record AddCommentRequest(string Content);