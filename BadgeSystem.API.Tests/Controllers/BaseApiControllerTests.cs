using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace BadgeSystem.API.Tests.Controllers;

public class BaseApiControllerTests
{
    private class TestController : BaseApiController
    {
        public async Task<ActionResult<string>> TestExecuteAsyncSuccess()
        {
            return await ExecuteAsync(async () =>
            {
                await Task.CompletedTask;
                return "Success";
            });
        }

        public async Task<IActionResult> TestExecuteAsyncSuccessNonGeneric()
        {
            return await ExecuteAsync(async () =>
            {
                await Task.CompletedTask;
                return "Success";
            }, true);
        }

        public async Task<ActionResult<string>> TestExecuteAsyncUnauthorized()
        {
            return await ExecuteAsync<string>(async () =>
            {
                await Task.CompletedTask;
                throw new UnauthorizedAccessException("Not authorized");
            });
        }

        public async Task<ActionResult<string>> TestExecuteAsyncNotFound()
        {
            return await ExecuteAsync<string>(async () =>
            {
                await Task.CompletedTask;
                throw new KeyNotFoundException("Not found");
            });
        }

        public async Task<ActionResult<string>> TestExecuteAsyncBadRequest()
        {
            return await ExecuteAsync<string>(async () =>
            {
                await Task.CompletedTask;
                throw new ArgumentException("Bad argument");
            });
        }

        public async Task<ActionResult<string>> TestExecuteAsyncServerError()
        {
            return await ExecuteAsync<string>(async () =>
            {
                await Task.CompletedTask;
                throw new Exception("Server error");
            });
        }

        public void TestEnsureIsAdmin()
        {
            EnsureIsAdmin();
        }

        public void TestEnsureIsAdminOrManager()
        {
            EnsureIsAdminOrManager();
        }

        public void TestEnsureCanAccessUserAllowed(int userId)
        {
            EnsureCanAccessUser(userId);
        }

        public void TestEnsureCanAccessDepartmentAllowed(int departmentId)
        {
            EnsureCanAccessDepartment(departmentId);
        }
    }

    private TestController CreateController(User user)
    {
        var controller = new TestController();
        var httpContext = new DefaultHttpContext();
        httpContext.Items["User"] = user;
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        return controller;
    }

    [Fact]
    public async Task ExecuteAsync_Success_ReturnsOkResult()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act
        var result = await controller.TestExecuteAsyncSuccess();

        // Assert
        var okResult = Assert.IsType<ActionResult<string>>(result);
        var okObjectResult = Assert.IsType<OkObjectResult>(okResult.Result);
        Assert.Equal("Success", okObjectResult.Value);
    }

    [Fact]
    public async Task ExecuteAsync_NonGeneric_Success_ReturnsOkResult()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act
        var result = await controller.TestExecuteAsyncSuccessNonGeneric();

        // Assert
        var okObjectResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Success", okObjectResult.Value);
    }

    [Fact]
    public async Task ExecuteAsync_UnauthorizedException_ReturnsUnauthorizedResult()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act
        var result = await controller.TestExecuteAsyncUnauthorized();

        // Assert
        var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result.Result);
        Assert.NotNull(unauthorizedResult.Value);
        var json = System.Text.Json.JsonSerializer.Serialize(unauthorizedResult.Value);
        Assert.Contains("Not authorized", json);
    }

    [Fact]
    public async Task ExecuteAsync_KeyNotFoundException_ReturnsNotFoundResult()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act
        var result = await controller.TestExecuteAsyncNotFound();

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.NotNull(notFoundResult.Value);
        var json = System.Text.Json.JsonSerializer.Serialize(notFoundResult.Value);
        Assert.Contains("Not found", json);
    }

    [Fact]
    public async Task ExecuteAsync_ArgumentException_ReturnsBadRequestResult()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act
        var result = await controller.TestExecuteAsyncBadRequest();

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
        var json = System.Text.Json.JsonSerializer.Serialize(badRequestResult.Value);
        Assert.Contains("Bad argument", json);
    }

    [Fact]
    public async Task ExecuteAsync_GenericException_ReturnsServerError()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act
        var result = await controller.TestExecuteAsyncServerError();

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
    }

    [Fact]
    public void EnsureIsAdmin_UserIsAdmin_DoesNotThrow()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act & Assert
        controller.TestEnsureIsAdmin(); // Should not throw
    }

    [Fact]
    public void EnsureIsAdmin_UserIsNotAdmin_ThrowsUnauthorized()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Employee" };
        var controller = CreateController(user);

        // Act & Assert
        Assert.Throws<UnauthorizedAccessException>(() => controller.TestEnsureIsAdmin());
    }

    [Fact]
    public void EnsureIsAdminOrManager_UserIsAdmin_DoesNotThrow()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act & Assert
        controller.TestEnsureIsAdminOrManager(); // Should not throw
    }

    [Fact]
    public void EnsureIsAdminOrManager_UserIsManager_DoesNotThrow()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Manager" };
        var controller = CreateController(user);

        // Act & Assert
        controller.TestEnsureIsAdminOrManager(); // Should not throw
    }

    [Fact]
    public void EnsureIsAdminOrManager_UserIsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Employee" };
        var controller = CreateController(user);

        // Act & Assert
        Assert.Throws<UnauthorizedAccessException>(() => controller.TestEnsureIsAdminOrManager());
    }

    [Fact]
    public void EnsureCanAccessUser_AdminCanAccessAnyUser()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin" };
        var controller = CreateController(user);

        // Act & Assert
        controller.TestEnsureCanAccessUserAllowed(999); // Should not throw
    }

    [Fact]
    public void EnsureCanAccessUser_UserCanAccessSelf()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Employee" };
        var controller = CreateController(user);

        // Act & Assert
        controller.TestEnsureCanAccessUserAllowed(1); // Should not throw
    }

    [Fact]
    public void EnsureCanAccessUser_UserCannotAccessOtherUser_ThrowsUnauthorized()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Employee" };
        var controller = CreateController(user);

        // Act & Assert
        Assert.Throws<UnauthorizedAccessException>(() => controller.TestEnsureCanAccessUserAllowed(2));
    }

    [Fact]
    public void EnsureCanAccessDepartment_AdminCanAccessAnyDepartment()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Admin", DepartmentId = 1 };
        var controller = CreateController(user);

        // Act & Assert
        controller.TestEnsureCanAccessDepartmentAllowed(999); // Should not throw
    }

    [Fact]
    public void EnsureCanAccessDepartment_ManagerCanAccessOwnDepartment()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Manager", DepartmentId = 5 };
        var controller = CreateController(user);

        // Act & Assert
        controller.TestEnsureCanAccessDepartmentAllowed(5); // Should not throw
    }

    [Fact]
    public void EnsureCanAccessDepartment_ManagerCannotAccessOtherDepartment_ThrowsUnauthorized()
    {
        // Arrange
        var user = new User { Id = 1, Role = "Manager", DepartmentId = 5 };
        var controller = CreateController(user);

        // Act & Assert
        Assert.Throws<UnauthorizedAccessException>(() => controller.TestEnsureCanAccessDepartmentAllowed(10));
    }
}
