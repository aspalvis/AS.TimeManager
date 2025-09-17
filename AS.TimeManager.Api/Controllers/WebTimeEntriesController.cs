namespace AS.TimeManager.Api.Controllers;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("web/timeentries")]
[Authorize(Policy = "WebPolicy")]
public class WebTimeEntriesController : Controller
{
    private readonly ITimeEntryService _timeEntryService;

    public WebTimeEntriesController(ITimeEntryService timeEntryService)
    {
        _timeEntryService = timeEntryService;
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartTimer([FromBody] StartTimeEntryDto startDto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var timeEntry = await _timeEntryService.StartTimerAsync(startDto, userId);
            return Json(timeEntry);
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/stop")]
    public async Task<IActionResult> StopTimer(int id, [FromBody] StopTimeEntryDto? stopDto = null)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var timeEntry = await _timeEntryService.StopTimerAsync(id, stopDto, userId);
        if (timeEntry == null)
        {
            return NotFound();
        }
        return Json(timeEntry);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTimeEntryDto createDto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var timeEntry = await _timeEntryService.CreateAsync(createDto, userId);
            return Json(timeEntry);
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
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
        return Ok();
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}