using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SondaPM.API.Data;
using SondaPM.API.Models;

namespace SondaPM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _db.Projects
            .Include(p => p.Manager)
            .Include(p => p.Members.Where(m => m.IsActive))
            .Include(p => p.Tasks)
            .Select(p => new
            {
                p.ProjectId,
                p.Code,
                p.Name,
                p.Status,
                p.Priority,
                p.Budget,
                p.StartDate,
                p.EndDate,
                ManagerName = p.Manager != null ? p.Manager.FullName : null,
                TeamSize = p.Members.Count(m => m.IsActive),
                TotalTasks = p.Tasks.Count,
                CompletedTasks = p.Tasks.Count(t => t.Status == "Done"),
                CriticalPending = p.Tasks.Count(t => t.Priority == "Critical" && t.Status != "Done")
            })
            .ToListAsync();

        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _db.Projects
            .Include(p => p.Manager)
            .Include(p => p.Members.Where(m => m.IsActive))
                .ThenInclude(m => m.User)
            .Include(p => p.Sprints)
            .Include(p => p.Tasks)
                .ThenInclude(t => t.AssignedUser)
            .FirstOrDefaultAsync(p => p.ProjectId == id);

        if (project == null) return NotFound(new { message = "Proyecto no encontrado" });

        return Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
    {
        var count = await _db.Projects.CountAsync() + 1;
        var project = new Project
        {
            Code = $"PROJ-{count:D3}",
            Name = request.Name,
            Description = request.Description,
            Priority = request.Priority ?? "Medium",
            Budget = request.Budget,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            CreatedBy = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value),
            ManagerId = request.ManagerId
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = project.ProjectId }, project);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project == null) return NotFound();

        project.Status = request.Status;
        project.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Estado actualizado", status = request.Status });
    }

    [HttpGet("{id}/dashboard")]
    public async Task<IActionResult> GetDashboard(int id)
    {
        var result = await _db.Database
            .SqlQueryRaw<ProjectDashboard>("EXEC sp_GetProjectDashboard @p0", id)
            .ToListAsync();

        return Ok(result.FirstOrDefault());
    }
}

public record CreateProjectRequest(
    string Name, string? Description, string? Priority,
    decimal? Budget, DateOnly StartDate, DateOnly? EndDate, int? ManagerId);

public record UpdateStatusRequest(string Status);

public class ProjectDashboard
{
    public int ProjectId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public decimal? Budget { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? ManagerName { get; set; }
    public int TotalTasks { get; set; }
    public int Done { get; set; }
    public int InProgress { get; set; }
    public int Backlog { get; set; }
    public int CriticalPending { get; set; }
    public decimal TotalEstimatedHours { get; set; }
    public decimal TotalActualHours { get; set; }
    public int TeamSize { get; set; }
}