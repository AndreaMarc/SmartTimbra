using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/departments")]
public class DepartmentsController : BaseApiController
{
    private readonly DepartmentService _departmentService;

    public DepartmentsController(DepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    /// <summary>
    /// Gets all departments in the system
    /// </summary>
    /// <returns>List of departments</returns>
    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAllDepartments()
    {
        return await ExecuteAsync(() => _departmentService.GetAllDepartmentsAsync());
    }

    /// <summary>
    /// Gets a specific department by ID
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <returns>Department details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartmentById(int id)
    {
        return await ExecuteAsync(async () =>
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            return department ?? throw new KeyNotFoundException($"Department with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new department (Admin only)
    /// </summary>
    /// <param name="request">Department creation data</param>
    /// <returns>Created department</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var department = await _departmentService.CreateDepartmentAsync(request);
            if (department == null)
                throw new InvalidOperationException("Failed to create department");
            return CreatedAtAction(nameof(GetDepartmentById), new { id = department.Id }, department);
        }, true);
    }

    /// <summary>
    /// Updates an existing department (Admin only)
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <param name="request">Updated department data</param>
    /// <returns>Updated department</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentDto>> UpdateDepartment(int id, [FromBody] CreateDepartmentRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var department = await _departmentService.UpdateDepartmentAsync(id, request);
            return department ?? throw new KeyNotFoundException($"Department with ID {id} not found");
        });
    }

    /// <summary>
    /// Deletes a department permanently (Admin only)
    /// </summary>
    /// <param name="id">Department ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var result = await _departmentService.DeleteDepartmentAsync(id);
            if (!result)
                throw new KeyNotFoundException($"Department with ID {id} not found");
            return NoContent();
        }, true);
    }
}
