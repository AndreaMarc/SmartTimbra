using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/users")]
public class UsersController : BaseApiController
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Gets all users (Admin only)
    /// </summary>
    /// <returns>List of all users</returns>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<UserDto>>> GetAllUsers()
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _userService.GetAllUsersAsync());
    }

    /// <summary>
    /// Gets a specific user by ID
    /// Users can access their own data, Admin/Manager can access all
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(int id)
    {
        EnsureCanAccessUser(id);
        return await ExecuteAsync(async () =>
        {
            var user = await _userService.GetUserByIdAsync(id);
            return user ?? throw new KeyNotFoundException($"User with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new user (Admin only)
    /// </summary>
    /// <param name="request">User creation data</param>
    /// <returns>Created user</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var user = await _userService.CreateUserAsync(request);
            if (user == null)
                throw new InvalidOperationException("Username or email already exists");
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }, true);
    }

    /// <summary>
    /// Updates an existing user
    /// Users can update their own data (except role), Admin can update all
    /// </summary>
    /// <param name="id">User ID</param>
    /// <param name="request">Updated user data</param>
    /// <returns>Updated user</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        // Users can modify only themselves (excluding role), admin can modify all
        EnsureCanAccessUser(id);

        // BUSINESS RULE: Only Admin can modify roles
        if (!IsAdmin && !string.IsNullOrEmpty(request.Role))
            throw new UnauthorizedAccessException("Only Admin can modify user roles");

        return await ExecuteAsync(async () =>
        {
            var user = await _userService.UpdateUserAsync(id, request);
            return user ?? throw new KeyNotFoundException("User not found or email already exists");
        });
    }

    /// <summary>
    /// Deletes a user permanently (Admin only)
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
                throw new KeyNotFoundException($"User with ID {id} not found");
            return NoContent();
        }, true);
    }

    /// <summary>
    /// Generates and returns QR code image for user badge
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>QR code image (PNG)</returns>
    [HttpGet("{id}/qrcode")]
    public async Task<IActionResult> GetUserQRCode(int id)
    {
        EnsureCanAccessUser(id);
        return await ExecuteAsync(async () =>
        {
            var qrCode = await _userService.GetUserQRCodeAsync(id);
            if (qrCode == null)
                throw new KeyNotFoundException($"User with ID {id} not found");
            return File(qrCode, "image/png");
        }, true);
    }

    /// <summary>
    /// Gets all users in a specific department (Admin/Manager only)
    /// </summary>
    /// <param name="departmentId">Department ID</param>
    /// <returns>List of users in the department</returns>
    [HttpGet("department/{departmentId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<UserDto>>> GetUsersByDepartment(int departmentId)
    {
        EnsureIsAdminOrManager();
        EnsureCanAccessDepartment(departmentId);
        return await ExecuteAsync(() => _userService.GetUsersByDepartmentAsync(departmentId));
    }
}
