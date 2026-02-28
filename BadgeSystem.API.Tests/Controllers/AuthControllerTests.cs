using BadgeSystem.API.Controllers;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using BadgeSystem.API.Tests.Helpers;
using BadgeSystem.API.Utils;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace BadgeSystem.API.Tests.Controllers;

public class AuthControllerTests
{
    private readonly IConfiguration _configuration;

    public AuthControllerTests()
    {
        var inMemorySettings = new Dictionary<string, string>
        {
            {"JwtSettings:SecretKey", "TestSecretKeyWith32CharactersMinimumRequired123!"},
            {"JwtSettings:Issuer", "TestIssuer"},
            {"JwtSettings:Audience", "TestAudience"},
            {"JwtSettings:ExpiresInMinutes", "60"}
        };
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings!)
            .Build();
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);

        var loginRequest = new LoginRequest
        {
            Username = "admin",
            Password = "Password123!"
        };

        // Act
        var result = await controller.Login(loginRequest);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);

        var loginRequest = new LoginRequest
        {
            Username = "admin",
            Password = "WrongPassword"
        };

        // Act
        var result = await controller.Login(loginRequest);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Login_InvalidModelState_ReturnsBadRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);
        controller.ModelState.AddModelError("Username", "Required");

        var loginRequest = new LoginRequest();

        // Act
        var result = await controller.Login(loginRequest);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task GetCurrentUser_AuthenticatedUser_ReturnsOkWithUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);

        // Mock HttpContext with UserId
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.HttpContext.Items["UserId"] = 1;

        // Act
        var result = await controller.GetCurrentUser();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task GetCurrentUser_NotAuthenticated_ReturnsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);

        // Mock HttpContext without UserId
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        // Act
        var result = await controller.GetCurrentUser();

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task GetCurrentUser_InvalidUserId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);

        // Mock HttpContext with invalid UserId
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.HttpContext.Items["UserId"] = 999;

        // Act
        var result = await controller.GetCurrentUser();

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Login_ReturnsTokenAndUserInfo()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);

        var loginRequest = new LoginRequest
        {
            Username = "manager",
            Password = "Password123!"
        };

        // Act
        var result = await controller.Login(loginRequest);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;

        // Verify the response structure
        var response = okResult!.Value;
        response.Should().NotBeNull();

        // Use reflection to check properties exist
        var tokenProp = response!.GetType().GetProperty("Token");
        var userProp = response.GetType().GetProperty("User");

        tokenProp.Should().NotBeNull();
        userProp.Should().NotBeNull();

        var token = tokenProp!.GetValue(response) as string;
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsCompleteUserInfo()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var jwtHelper = new JwtHelper(_configuration);
        var authService = new AuthService(context, jwtHelper);
        var controller = new AuthController(authService);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.HttpContext.Items["UserId"] = 3; // Employee user

        // Act
        var result = await controller.GetCurrentUser();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;

        var userDto = okResult!.Value;
        userDto.Should().NotBeNull();

        // Verify user properties using reflection
        var usernameProp = userDto!.GetType().GetProperty("Username");
        var roleProp = userDto.GetType().GetProperty("Role");
        var deptNameProp = userDto.GetType().GetProperty("DepartmentName");

        usernameProp.Should().NotBeNull();
        roleProp.Should().NotBeNull();
        deptNameProp.Should().NotBeNull();

        usernameProp!.GetValue(userDto).Should().Be("employee");
        roleProp!.GetValue(userDto).Should().Be("Employee");
        deptNameProp!.GetValue(userDto).Should().Be("Sales");
    }
}
