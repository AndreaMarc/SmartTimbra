using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    private User? GetCurrentUser()
    {
        return HttpContext.Items["User"] as User;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Gli utenti possono vedere solo se stessi, tranne admin e manager
        if (currentUser.Role == "Employee" && currentUser.Id != id)
            return Forbid();

        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
            return NotFound(new { message = "Utente non trovato" });

        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userService.CreateUserAsync(request);

        if (user == null)
            return BadRequest(new { message = "Username o email già esistenti" });

        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Gli utenti possono modificare solo se stessi (escluso il ruolo), admin può modificare tutti
        if (currentUser.Role == "Employee" && currentUser.Id != id)
            return Forbid();

        if (currentUser.Role != "Admin" && !string.IsNullOrEmpty(request.Role))
            return Forbid();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userService.UpdateUserAsync(id, request);

        if (user == null)
            return NotFound(new { message = "Utente non trovato o email già esistente" });

        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        var result = await _userService.DeleteUserAsync(id);

        if (!result)
            return NotFound(new { message = "Utente non trovato" });

        return NoContent();
    }

    [HttpGet("{id}/qrcode")]
    public async Task<IActionResult> GetUserQRCode(int id)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Gli utenti possono vedere solo il proprio QR code, tranne admin
        if (currentUser.Role != "Admin" && currentUser.Id != id)
            return Forbid();

        var qrCode = await _userService.GetUserQRCodeAsync(id);

        if (qrCode == null)
            return NotFound(new { message = "Utente non trovato" });

        return File(qrCode, "image/png");
    }

    [HttpGet("department/{departmentId}")]
    public async Task<IActionResult> GetUsersByDepartment(int departmentId)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Manager può vedere solo il proprio reparto, admin può vedere tutti
        if (currentUser.Role == "Manager" && currentUser.DepartmentId != departmentId)
            return Forbid();

        if (currentUser.Role == "Employee")
            return Forbid();

        var users = await _userService.GetUsersByDepartmentAsync(departmentId);
        return Ok(users);
    }
}
