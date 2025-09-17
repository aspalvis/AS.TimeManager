namespace AS.TimeManager.Api.Controllers;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("web/projects")]
[Authorize(Policy = "WebPolicy")]
public class WebProjectsController : Controller
{
    private readonly IProjectService _projectService;

    public WebProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var project = await _projectService.GetByIdAsync(id, userId);
        if (project == null)
        {
            return NotFound();
        }

        return Json(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectDto createDto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var project = await _projectService.CreateAsync(createDto, userId);
            return Json(project);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectDto updateDto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var project = await _projectService.UpdateAsync(id, updateDto, userId);
            if (project == null)
            {
                return NotFound();
            }
            return Json(project);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/archive")]
    public async Task<IActionResult> Archive(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var result = await _projectService.ArchiveAsync(id, userId);
        if (!result)
        {
            return NotFound();
        }
        return Ok();
    }

    [HttpPost("{id}/unarchive")]
    public async Task<IActionResult> Unarchive(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var result = await _projectService.UnarchiveAsync(id, userId);
        if (!result)
        {
            return NotFound();
        }
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var result = await _projectService.DeleteAsync(id, userId);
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