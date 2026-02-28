using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly DepartmentService _departmentService;

    public DepartmentsController(DepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    private User? GetCurrentUser()
    {
        return HttpContext.Items["User"] as User;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDepartments()
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        var departments = await _departmentService.GetAllDepartmentsAsync();
        return Ok(departments);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDepartmentById(int id)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        var department = await _departmentService.GetDepartmentByIdAsync(id);

        if (department == null)
            return NotFound(new { message = "Reparto non trovato" });

        return Ok(department);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var department = await _departmentService.CreateDepartmentAsync(request);

        if (department == null)
            return BadRequest(new { message = "Errore nella creazione del reparto" });

        return CreatedAtAction(nameof(GetDepartmentById), new { id = department.Id }, department);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] CreateDepartmentRequest request)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var department = await _departmentService.UpdateDepartmentAsync(id, request);

        if (department == null)
            return NotFound(new { message = "Reparto non trovato" });

        return Ok(department);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        var result = await _departmentService.DeleteDepartmentAsync(id);

        if (!result)
            return NotFound(new { message = "Reparto non trovato" });

        return NoContent();
    }
}
