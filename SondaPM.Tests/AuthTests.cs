using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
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

    // TEST 1: Registro exitoso
    [Fact]
    public async System.Threading.Tasks.Task Register_DebeRetornar201_CuandoDatosValidos()
    {
        // ARRANGE — preparar
        var db = GetInMemoryDb();
        var config = GetConfig();
        var controller = new AuthController(db, config);
        var request = new RegisterRequest(
            "test@sonda.com", "Test User", "123456", "Developer", "TI"
        );

        // ACT — ejecutar
        var result = await controller.Register(request);

        // ASSERT — verificar
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, createdResult.StatusCode);
    }

    // TEST 2: Email duplicado debe fallar
    [Fact]
    public async System.Threading.Tasks.Task Register_DebeRetornar400_CuandoEmailYaExiste()
    {
        // ARRANGE
        var db = GetInMemoryDb();
        var config = GetConfig();
        var controller = new AuthController(db, config);
        var request = new RegisterRequest(
            "duplicado@sonda.com", "User 1", "123456", "Developer", "TI"
        );

        // ACT — registramos dos veces el mismo email
        await controller.Register(request);
        var result = await controller.Register(request);

        // ASSERT — el segundo debe fallar
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequest.StatusCode);
    }

    // TEST 3: Login con credenciales incorrectas
    [Fact]
    public async System.Threading.Tasks.Task Login_DebeRetornar401_CuandoPasswordIncorrecto()
    {
        // ARRANGE
        var db = GetInMemoryDb();
        var config = GetConfig();
        var controller = new AuthController(db, config);

        // Primero registramos
        await controller.Register(new RegisterRequest(
            "felipe@sonda.com", "Felipe", "password123", "Developer", "TI"
        ));

        // ACT — intentamos login con password malo
        var result = await controller.Login(
            new LoginRequest("felipe@sonda.com", "passwordMalo")
        );

        // ASSERT
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(401, unauthorized.StatusCode);
    }
}