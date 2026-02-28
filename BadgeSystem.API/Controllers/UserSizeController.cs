using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/ppe/sizes")]
public class UserSizeController : BaseApiController
{
    private readonly UserSizeService _sizeService;

    public UserSizeController(UserSizeService sizeService)
    {
        _sizeService = sizeService;
    }

    /// <summary>
    /// Ottiene tutte le taglie di un utente (Admin/Manager)
    /// </summary>
    [HttpGet("user/{userId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<UserSizeDto>>> GetUserSizes(int userId)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _sizeService.GetUserSizesAsync(userId));
    }

    /// <summary>
    /// Ottiene le taglie dell'utente corrente
    /// </summary>
    [HttpGet("my")]
    [Authorize]
    public async Task<ActionResult<List<UserSizeDto>>> GetMySizes()
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _sizeService.GetUserSizesAsync(userId));
    }

    /// <summary>
    /// Ottiene lo stato del form taglie dell'utente corrente
    /// </summary>
    [HttpGet("form-status")]
    [Authorize]
    public async Task<ActionResult<SizeFormStatusDto>> GetSizeFormStatus()
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _sizeService.GetSizeFormStatusAsync(userId));
    }

    /// <summary>
    /// Ottiene la taglia di un utente per uno specifico tipo DPI
    /// </summary>
    [HttpGet("user/{userId}/type/{ppeTypeId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<UserSizeDto>> GetUserSizeByType(int userId, int ppeTypeId)
    {
        EnsureIsAdminOrManager();
        var size = await _sizeService.GetUserSizeByTypeAsync(userId, ppeTypeId);

        if (size == null)
            return NotFound(new { message = "Size not found for this PPE type" });

        return Ok(size);
    }

    /// <summary>
    /// Crea o aggiorna una taglia per l'utente corrente
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<UserSizeDto>> CreateOrUpdate([FromBody] CreateUserSizeDto dto)
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _sizeService.CreateOrUpdateUserSizeAsync(userId, dto));
    }

    /// <summary>
    /// Submit completo del form taglie (primo accesso)
    /// </summary>
    [HttpPost("submit-form")]
    [Authorize]
    public async Task<IActionResult> SubmitSizeForm([FromBody] SizeFormSubmissionDto dto)
    {
        var userId = CurrentUserId;
        await _sizeService.SubmitSizeFormAsync(userId, dto);
        return Ok(new { message = "Size form submitted successfully" });
    }

    /// <summary>
    /// Aggiorna una taglia specifica dell'utente corrente
    /// </summary>
    [HttpPut("{ppeTypeId}")]
    [Authorize]
    public async Task<ActionResult<UserSizeDto>> Update(int ppeTypeId, [FromBody] UpdateUserSizeDto dto)
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _sizeService.UpdateUserSizeAsync(userId, ppeTypeId, dto));
    }

    /// <summary>
    /// Elimina una taglia dell'utente corrente
    /// </summary>
    [HttpDelete("{ppeTypeId}")]
    [Authorize]
    public async Task<IActionResult> Delete(int ppeTypeId)
    {
        var userId = CurrentUserId;
        await _sizeService.DeleteUserSizeAsync(userId, ppeTypeId);
        return Ok(new { message = "Size deleted successfully" });
    }

    /// <summary>
    /// Crea o aggiorna taglie per un utente specifico (Admin/Manager)
    /// </summary>
    [HttpPost("user/{userId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<UserSizeDto>> CreateOrUpdateForUser(int userId, [FromBody] CreateUserSizeDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _sizeService.CreateOrUpdateUserSizeAsync(userId, dto));
    }

    /// <summary>
    /// Aggiorna una taglia per un utente specifico (Admin/Manager)
    /// </summary>
    [HttpPut("user/{userId}/type/{ppeTypeId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<UserSizeDto>> UpdateForUser(int userId, int ppeTypeId, [FromBody] UpdateUserSizeDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _sizeService.UpdateUserSizeAsync(userId, ppeTypeId, dto));
    }

    /// <summary>
    /// Elimina una taglia per un utente specifico (Admin/Manager)
    /// </summary>
    [HttpDelete("user/{userId}/type/{ppeTypeId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> DeleteForUser(int userId, int ppeTypeId)
    {
        EnsureIsAdminOrManager();
        await _sizeService.DeleteUserSizeAsync(userId, ppeTypeId);
        return Ok(new { message = "Size deleted successfully" });
    }
}
