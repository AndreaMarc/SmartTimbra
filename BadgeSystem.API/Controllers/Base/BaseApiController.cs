using BadgeSystem.API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers.Base;

/// <summary>
/// Base controller for all API controllers with common functionality
/// Provides user context and authorization helpers
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Gets the current authenticated user from HttpContext
    /// </summary>
    protected User CurrentUser
    {
        get
        {
            var user = HttpContext.Items["User"] as User;
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found in context");
            }
            return user;
        }
    }

    /// <summary>
    /// Gets the current user's ID
    /// </summary>
    protected int CurrentUserId => CurrentUser.Id;

    /// <summary>
    /// Checks if current user is Admin
    /// </summary>
    protected bool IsAdmin => CurrentUser.Role == "Admin";

    /// <summary>
    /// Checks if current user is Manager
    /// </summary>
    protected bool IsManager => CurrentUser.Role == "Manager";

    /// <summary>
    /// Checks if current user is Employee
    /// </summary>
    protected bool IsEmployee => CurrentUser.Role == "Employee";

    /// <summary>
    /// Checks if current user is Admin or Manager
    /// </summary>
    protected bool IsAdminOrManager => IsAdmin || IsManager;

    /// <summary>
    /// Gets the current user's department ID
    /// </summary>
    protected int? CurrentUserDepartmentId => CurrentUser.DepartmentId;

    /// <summary>
    /// Executes an async action and returns appropriate HTTP response
    /// Handles common exceptions and error responses
    /// </summary>
    protected async Task<ActionResult<T>> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            var result = await action();
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Executes an async action and returns appropriate HTTP response (non-generic version)
    /// Handles common exceptions and error responses
    /// </summary>
    protected async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action, bool _)
    {
        try
        {
            var result = await action();
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Executes an async action without return value
    /// </summary>
    protected async Task<ActionResult> ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action();
            return Ok();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred", error = ex.Message });
        }
    }

    /// <summary>
    /// Ensures current user can access data for a specific user
    /// Employees can only access their own data
    /// Managers can access their department's data
    /// Admins can access all data
    /// </summary>
    protected void EnsureCanAccessUser(int userId)
    {
        if (IsAdmin) return;

        if (IsEmployee && CurrentUserId != userId)
        {
            throw new UnauthorizedAccessException("You can only access your own data");
        }

        // For managers, would need to check if user is in their department
        // This could be enhanced with department validation
    }

    /// <summary>
    /// Ensures current user has permission for a specific department
    /// Managers can only access their own department
    /// Admins can access all departments
    /// </summary>
    protected void EnsureCanAccessDepartment(int? departmentId)
    {
        if (IsAdmin) return;

        if (IsManager && departmentId.HasValue && CurrentUserDepartmentId != departmentId)
        {
            throw new UnauthorizedAccessException("You can only access your own department");
        }
    }

    /// <summary>
    /// Ensures current user is Admin
    /// </summary>
    protected void EnsureIsAdmin()
    {
        if (!IsAdmin)
        {
            throw new UnauthorizedAccessException("Admin role required");
        }
    }

    /// <summary>
    /// Ensures current user is Admin or Manager
    /// </summary>
    protected void EnsureIsAdminOrManager()
    {
        if (!IsAdminOrManager)
        {
            throw new UnauthorizedAccessException("Admin or Manager role required");
        }
    }
}
