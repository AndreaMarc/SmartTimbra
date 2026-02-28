using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/leave")]
public class LeaveController : BaseApiController
{
    private readonly LeaveService _leaveService;
    private readonly ILogger<LeaveController> _logger;

    public LeaveController(LeaveService leaveService, ILogger<LeaveController> logger)
    {
        _leaveService = leaveService;
        _logger = logger;
    }

    // ============ Leave Types ============

    /// <summary>
    /// Gets all leave types with optional filter for inactive types
    /// </summary>
    /// <param name="includeInactive">Include inactive leave types in results</param>
    /// <returns>List of leave types</returns>
    [HttpGet("types")]
    public async Task<ActionResult<List<LeaveTypeDto>>> GetAllLeaveTypes([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _leaveService.GetAllLeaveTypesAsync(includeInactive));
    }

    /// <summary>
    /// Gets a specific leave type by ID
    /// </summary>
    /// <param name="id">Leave type ID</param>
    /// <returns>Leave type details</returns>
    [HttpGet("types/{id}")]
    public async Task<ActionResult<LeaveTypeDto>> GetLeaveTypeById(int id)
    {
        return await ExecuteAsync(async () =>
        {
            var type = await _leaveService.GetLeaveTypeByIdAsync(id);
            return type ?? throw new KeyNotFoundException($"Leave type with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new leave type (Admin only)
    /// </summary>
    /// <param name="dto">Leave type creation data</param>
    /// <returns>Created leave type</returns>
    [HttpPost("types")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateLeaveType([FromBody] CreateLeaveTypeDto dto)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var type = await _leaveService.CreateLeaveTypeAsync(dto);
            return CreatedAtAction(nameof(GetLeaveTypeById), new { id = type.Id }, type);
        }, true);
    }

    /// <summary>
    /// Updates an existing leave type (Admin only)
    /// </summary>
    /// <param name="id">Leave type ID</param>
    /// <param name="dto">Updated leave type data</param>
    /// <returns>Updated leave type</returns>
    [HttpPut("types/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LeaveTypeDto>> UpdateLeaveType(int id, [FromBody] UpdateLeaveTypeDto dto)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var type = await _leaveService.UpdateLeaveTypeAsync(id, dto);
            return type ?? throw new KeyNotFoundException($"Leave type with ID {id} not found");
        });
    }

    // ============ Leave Balance ============

    /// <summary>
    /// Gets all leave balances with optional year and department filters (Admin/Manager only)
    /// </summary>
    /// <param name="year">Optional year filter (defaults to current year)</param>
    /// <param name="departmentId">Optional department filter</param>
    /// <returns>List of leave balances</returns>
    [HttpGet("balance")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<LeaveBalanceDto>>> GetAllLeaveBalances(
        [FromQuery] int? year = null,
        [FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _leaveService.GetAllLeaveBalancesAsync(year, departmentId));
    }

    /// <summary>
    /// Gets leave balance for a specific user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="year">Optional year filter (defaults to current year)</param>
    /// <returns>User's leave balance</returns>
    [HttpGet("balance/user/{userId}")]
    public async Task<ActionResult<LeaveBalanceDto>> GetLeaveBalanceByUser(int userId, [FromQuery] int? year = null)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(async () =>
        {
            var balance = await _leaveService.GetLeaveBalanceByUserAsync(userId, year);
            return balance ?? throw new KeyNotFoundException($"Leave balance for user {userId} not found");
        });
    }

    /// <summary>
    /// Creates a new leave balance (Admin only)
    /// </summary>
    /// <param name="dto">Leave balance creation data</param>
    /// <returns>Created leave balance</returns>
    [HttpPost("balance")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LeaveBalanceDto>> CreateLeaveBalance([FromBody] CreateLeaveBalanceDto dto)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _leaveService.CreateLeaveBalanceAsync(dto));
    }

    /// <summary>
    /// Updates an existing leave balance (Admin only)
    /// </summary>
    /// <param name="id">Leave balance ID</param>
    /// <param name="dto">Updated leave balance data</param>
    /// <returns>Updated leave balance</returns>
    [HttpPut("balance/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LeaveBalanceDto>> UpdateLeaveBalance(int id, [FromBody] UpdateLeaveBalanceDto dto)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var balance = await _leaveService.UpdateLeaveBalanceAsync(id, dto);
            return balance ?? throw new KeyNotFoundException($"Leave balance with ID {id} not found");
        });
    }

    // ============ Leave Requests ============

    /// <summary>
    /// Gets all leave requests with optional filters
    /// </summary>
    /// <param name="userId">Optional user ID filter</param>
    /// <param name="status">Optional status filter (Pending, Approved, Rejected, Cancelled)</param>
    /// <param name="startDate">Optional start date filter</param>
    /// <param name="endDate">Optional end date filter</param>
    /// <param name="departmentId">Optional department filter</param>
    /// <returns>List of leave requests</returns>
    [HttpGet("requests")]
    public async Task<ActionResult<List<LeaveRequestDto>>> GetAllLeaveRequests(
        [FromQuery] int? userId = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? departmentId = null)
    {
        return await ExecuteAsync(() => _leaveService.GetAllLeaveRequestsAsync(userId, status, startDate, endDate, departmentId));
    }

    /// <summary>
    /// Gets a specific leave request by ID
    /// </summary>
    /// <param name="id">Leave request ID</param>
    /// <returns>Leave request details</returns>
    [HttpGet("requests/{id}")]
    public async Task<ActionResult<LeaveRequestDto>> GetLeaveRequestById(int id)
    {
        return await ExecuteAsync(async () =>
        {
            var request = await _leaveService.GetLeaveRequestByIdAsync(id);
            return request ?? throw new KeyNotFoundException($"Leave request with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new leave request for the current user
    /// </summary>
    /// <param name="dto">Leave request creation data</param>
    /// <returns>Created leave request</returns>
    [HttpPost("requests")]
    public async Task<IActionResult> CreateLeaveRequest([FromBody] CreateLeaveRequestDto dto)
    {
        return await ExecuteAsync(async () =>
        {
            var request = await _leaveService.CreateLeaveRequestAsync(dto, CurrentUserId);
            if (request == null)
                throw new InvalidOperationException("Failed to create leave request");
            return CreatedAtAction(nameof(GetLeaveRequestById), new { id = request.Id }, request);
        }, true);
    }

    /// <summary>
    /// Updates an existing leave request (only if status is Pending)
    /// </summary>
    /// <param name="id">Leave request ID</param>
    /// <param name="dto">Updated leave request data</param>
    /// <returns>Updated leave request</returns>
    [HttpPut("requests/{id}")]
    public async Task<ActionResult<LeaveRequestDto>> UpdateLeaveRequest(int id, [FromBody] UpdateLeaveRequestDto dto)
    {
        return await ExecuteAsync(async () =>
        {
            var request = await _leaveService.UpdateLeaveRequestAsync(id, dto);
            return request ?? throw new InvalidOperationException("Leave request not found or cannot be modified");
        });
    }

    /// <summary>
    /// Approves a leave request (Admin/Manager only)
    /// </summary>
    /// <param name="id">Leave request ID</param>
    /// <param name="dto">Approval data with optional notes</param>
    /// <returns>Approved leave request</returns>
    [HttpPost("requests/{id}/approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<LeaveRequestDto>> ApproveLeaveRequest(int id, [FromBody] ApproveLeaveRequestDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(async () =>
        {
            // BUSINESS RULE: Only pending requests can be approved
            var request = await _leaveService.ApproveLeaveRequestAsync(id, CurrentUserId, dto);
            return request ?? throw new InvalidOperationException("Leave request not found or cannot be approved");
        });
    }

    /// <summary>
    /// Rejects a leave request (Admin/Manager only)
    /// </summary>
    /// <param name="id">Leave request ID</param>
    /// <param name="dto">Rejection data with mandatory reason</param>
    /// <returns>Rejected leave request</returns>
    [HttpPost("requests/{id}/reject")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<LeaveRequestDto>> RejectLeaveRequest(int id, [FromBody] RejectLeaveRequestDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(async () =>
        {
            // BUSINESS RULE: Only pending requests can be rejected
            var request = await _leaveService.RejectLeaveRequestAsync(id, CurrentUserId, dto);
            return request ?? throw new InvalidOperationException("Leave request not found or cannot be rejected");
        });
    }

    /// <summary>
    /// Cancels a leave request (user can cancel their own requests)
    /// </summary>
    /// <param name="id">Leave request ID</param>
    /// <returns>Success message</returns>
    [HttpPost("requests/{id}/cancel")]
    public async Task<IActionResult> CancelLeaveRequest(int id)
    {
        return await ExecuteAsync(async () =>
        {
            var success = await _leaveService.CancelLeaveRequestAsync(id, CurrentUserId);
            if (!success)
                throw new InvalidOperationException("Leave request not found or cannot be cancelled");
            return Ok(new { message = "Leave request cancelled successfully" });
        }, true);
    }

    /// <summary>
    /// Deletes a leave request permanently (Admin only)
    /// </summary>
    /// <param name="id">Leave request ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("requests/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteLeaveRequest(int id)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var success = await _leaveService.DeleteLeaveRequestAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Leave request with ID {id} not found");
            return NoContent();
        }, true);
    }

    // ============ Dashboard & Calendar ============

    /// <summary>
    /// Gets leave management dashboard statistics (Admin/Manager only)
    /// </summary>
    /// <param name="departmentId">Optional department filter</param>
    /// <returns>Dashboard with statistics and pending requests</returns>
    [HttpGet("dashboard")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<LeaveDashboardDto>> GetDashboard([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _leaveService.GetDashboardAsync(departmentId));
    }

    /// <summary>
    /// Gets leave calendar events for a specific date range
    /// </summary>
    /// <param name="startDate">Start date for calendar range</param>
    /// <param name="endDate">End date for calendar range</param>
    /// <param name="departmentId">Optional department filter</param>
    /// <param name="employeeGroupId">Optional employee group filter</param>
    /// <returns>List of calendar events with approved leaves</returns>
    [HttpGet("calendar")]
    public async Task<ActionResult<List<LeaveCalendarEventDto>>> GetCalendarEvents(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int? departmentId = null,
        [FromQuery] int? employeeGroupId = null)
    {
        return await ExecuteAsync(() => _leaveService.GetCalendarEventsAsync(startDate, endDate, departmentId, employeeGroupId));
    }

    // ============ Public Holidays ============

    /// <summary>
    /// Gets public holidays for a specific year
    /// </summary>
    /// <param name="year">Optional year filter (defaults to current year)</param>
    /// <returns>List of public holidays</returns>
    [HttpGet("holidays")]
    public async Task<ActionResult<List<PublicHolidayDto>>> GetPublicHolidays([FromQuery] int? year = null)
    {
        return await ExecuteAsync(() => _leaveService.GetPublicHolidaysAsync(year));
    }

    /// <summary>
    /// Creates a new public holiday (Admin only)
    /// </summary>
    /// <param name="dto">Public holiday data</param>
    /// <returns>Created public holiday</returns>
    [HttpPost("holidays")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PublicHolidayDto>> CreatePublicHoliday([FromBody] CreatePublicHolidayDto dto)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _leaveService.CreatePublicHolidayAsync(dto));
    }

    /// <summary>
    /// Deletes a public holiday (Admin only)
    /// </summary>
    /// <param name="id">Public holiday ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("holidays/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeletePublicHoliday(int id)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var success = await _leaveService.DeletePublicHolidayAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Public holiday with ID {id} not found");
            return NoContent();
        }, true);
    }
}
