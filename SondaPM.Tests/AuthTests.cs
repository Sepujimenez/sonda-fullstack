using Microsoft.EntityFrameworkCore;
using SondaPM.API.Controllers;
using SondaPM.API.Data;
using SondaPM.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace SondaPM.Tests;

public class AuthTests
{
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private IConfiguration GetConfig()
    {
        var config = new Dictionary<string, string?>
        {
            ["Jwt:Key"]         = "SondaPM_SuperSecretKey_2026_MustBe32Chars!!",
            ["Jwt:Issuer"]      = "SondaPM.API",
            ["Jwt:Audience"]    = "SondaPM.Client",
            ["Jwt:ExpiryHours"] = "8"
        };
        return new ConfigurationBuilder()
            .AddInMemoryCollection(config)
            .Build();
    }

    [Fact]
    public async System.Threading.Tasks.Task Register_DebeRetornar201_CuandoDatosValidos()
    {
        var db = GetInMemoryDb();
        var config = GetConfig();
        var controller = new AuthController(db, config);
        var request = new RegisterRequest(
            "test@sonda.com", "Test User", "123456", "Developer", "TI"
        );

        var result = await controller.Register(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, createdResult.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Register_DebeRetornar400_CuandoEmailYaExiste()
    {
        var db = GetInMemoryDb();
        var config = GetConfig();
        var controller = new AuthController(db, config);
        var request = new RegisterRequest(
            "duplicado@sonda.com", "User 1", "123456", "Developer", "TI"
        );

        await controller.Register(request);
        var result = await controller.Register(request);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequest.StatusCode);
    }

    [Fact]
    public async System.Threading.Tasks.Task Login_DebeRetornar401_CuandoPasswordIncorrecto()
    {
        var db = GetInMemoryDb();
        var config = GetConfig();
        var controller = new AuthController(db, config);

        await controller.Register(new RegisterRequest(
            "felipe@sonda.com", "Felipe", "password123", "Developer", "TI"
        ));

        var result = await controller.Login(
            new LoginRequest("felipe@sonda.com", "passwordMalo")
        );

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorized.StatusCode);
    }
}

public class ProjectTests
{
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private async System.Threading.Tasks.Task<User> CrearUsuario(AppDbContext db)
    {
        var user = new User
        {
            Email = "test@sonda.com",
            FullName = "Test User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            Role = "Manager",
            Department = "TI"
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async System.Threading.Tasks.Task Proyecto_DebeCrearse_ConDatosValidos()
    {
        var db = GetInMemoryDb();
        var user = await CrearUsuario(db);

        var proyecto = new Project
        {
            Code = "PROJ-001",
            Name = "Portal Cliente Sonda",
            Status = "Active",
            Priority = "High",
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            CreatedBy = user.UserId,
            ManagerId = user.UserId
        };

        db.Projects.Add(proyecto);
        await db.SaveChangesAsync();

        var proyectoGuardado = await db.Projects.FindAsync(proyecto.ProjectId);
        Assert.NotNull(proyectoGuardado);
        Assert.Equal("Portal Cliente Sonda", proyectoGuardado.Name);
        Assert.Equal("Active", proyectoGuardado.Status);
    }

    [Fact]
    public async System.Threading.Tasks.Task Tarea_DebeAsignarse_AProyectoExistente()
    {
        var db = GetInMemoryDb();
        var user = await CrearUsuario(db);

        var proyecto = new Project
        {
            Code = "PROJ-001",
            Name = "Test Project",
            Status = "Active",
            Priority = "Medium",
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            CreatedBy = user.UserId
        };
        db.Projects.Add(proyecto);
        await db.SaveChangesAsync();

        var tarea = new SondaPM.API.Models.Task
        {
            ProjectId = proyecto.ProjectId,
            Code = "TASK-001",
            Title = "Implementar login",
            Status = "Todo",
            Priority = "High",
            Type = "Feature",
            CreatedBy = user.UserId
        };
        db.Tasks.Add(tarea);
        await db.SaveChangesAsync();

        var tareaGuardada = await db.Tasks.FindAsync(tarea.TaskId);
        Assert.NotNull(tareaGuardada);
        Assert.Equal(proyecto.ProjectId, tareaGuardada.ProjectId);
        Assert.Equal("High", tareaGuardada.Priority);
    }

    [Fact]
    public async System.Threading.Tasks.Task Tarea_AlCompletarse_DebeRegistrarFecha()
    {
        var db = GetInMemoryDb();
        var user = await CrearUsuario(db);

        var proyecto = new Project
        {
            Code = "PROJ-001",
            Name = "Test",
            Status = "Active",
            Priority = "Medium",
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            CreatedBy = user.UserId
        };
        db.Projects.Add(proyecto);
        await db.SaveChangesAsync();

        var tarea = new SondaPM.API.Models.Task
        {
            ProjectId = proyecto.ProjectId,
            Code = "TASK-001",
            Title = "Tarea de prueba",
            Status = "InProgress",
            Priority = "Medium",
            Type = "Task",
            CreatedBy = user.UserId
        };
        db.Tasks.Add(tarea);
        await db.SaveChangesAsync();

        tarea.Status = "Done";
        tarea.CompletedAt = DateTime.UtcNow;
        tarea.ActualHours = 8;
        await db.SaveChangesAsync();

        var tareaCompletada = await db.Tasks.FindAsync(tarea.TaskId);
        Assert.Equal("Done", tareaCompletada!.Status);
        Assert.NotNull(tareaCompletada.CompletedAt);
        Assert.Equal(8, tareaCompletada.ActualHours);
    }
}