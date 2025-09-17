namespace AS.TimeManager.Api.Controllers;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class ApiTimeEntriesController : ControllerBase
{
    private readonly ITimeEntryService _timeEntryService;

    public ApiTimeEntriesController(ITimeEntryService timeEntryService)
    {
        _timeEntryService = timeEntryService;
    }

    /// <summary>
    /// Get all time entries for the authenticated user
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<IEnumerable<TimeEntryDto>>> GetTimeEntries()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var timeEntries = await _timeEntryService.GetAllAsync(userId);
        return Ok(timeEntries);
    }

    /// <summary>
    /// Get time entry by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<TimeEntryDto>> GetTimeEntry(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var timeEntry = await _timeEntryService.GetByIdAsync(id, userId);
        if (timeEntry == null)
        {
            return NotFound();
        }
        return Ok(timeEntry);
    }

    /// <summary>
    /// Create a new time entry
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<TimeEntryDto>> CreateTimeEntry(CreateTimeEntryDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var timeEntry = await _timeEntryService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetTimeEntry), new { id = timeEntry.Id }, timeEntry);
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Update an existing time entry
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<TimeEntryDto>> UpdateTimeEntry(int id, UpdateTimeEntryDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var timeEntry = await _timeEntryService.UpdateAsync(id, updateDto, userId);
            if (timeEntry == null)
            {
                return NotFound();
            }
            return Ok(timeEntry);
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Delete a time entry
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<IActionResult> DeleteTimeEntry(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var result = await _timeEntryService.DeleteAsync(id, userId);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

    /// <summary>
    /// Start a new timer
    /// </summary>
    [HttpPost("start")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<TimeEntryDto>> StartTimer(StartTimeEntryDto startDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var timeEntry = await _timeEntryService.StartTimerAsync(startDto, userId);
            return Ok(timeEntry);
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Stop the timer for a specific time entry
    /// </summary>
    [HttpPost("{id}/stop")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<TimeEntryDto>> StopTimer(int id, [FromBody] StopTimeEntryDto? stopDto = null)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var timeEntry = await _timeEntryService.StopTimerAsync(id, stopDto, userId);
        if (timeEntry == null)
        {
            return NotFound("No active time entry found with the specified ID");
        }
        return Ok(timeEntry);
    }

    /// <summary>
    /// Get the currently active time entry
    /// </summary>
    [HttpGet("active")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<TimeEntryDto?>> GetActiveEntry()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var timeEntry = await _timeEntryService.GetActiveEntryAsync(userId);
        return Ok(timeEntry);
    }

    /// <summary>
    /// Get time entries by date range
    /// </summary>
    [HttpGet("range")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<IEnumerable<TimeEntryDto>>> GetTimeEntriesByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var timeEntries = await _timeEntryService.GetByDateRangeAsync(startDate, endDate, userId);
        return Ok(timeEntries);
    }

    /// <summary>
    /// Get time entries by project
    /// </summary>
    [HttpGet("project/{projectId}")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<IEnumerable<TimeEntryDto>>> GetTimeEntriesByProject(int projectId)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var timeEntries = await _timeEntryService.GetByProjectAsync(projectId, userId);
            return Ok(timeEntries);
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}