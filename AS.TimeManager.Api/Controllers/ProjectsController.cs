namespace AS.TimeManager.Api.Controllers;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class ApiProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ApiProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>
    /// Get all projects for the authenticated user
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetProjects([FromQuery] bool includeArchived = false)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var projects = await _projectService.GetAllAsync(userId, includeArchived);
        return Ok(projects);
    }

    /// <summary>
    /// Get project summaries (lightweight version)
    /// </summary>
    [HttpGet("summaries")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<IEnumerable<ProjectSummaryDto>>> GetProjectSummaries([FromQuery] bool includeArchived = false)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var projectSummaries = await _projectService.GetSummariesAsync(userId, includeArchived);
        return Ok(projectSummaries);
    }

    /// <summary>
    /// Get active projects only
    /// </summary>
    [HttpGet("active")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetActiveProjects()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var projects = await _projectService.GetActiveProjectsAsync(userId);
        return Ok(projects);
    }

    /// <summary>
    /// Get project by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<ProjectDto>> GetProject(int id)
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
        return Ok(project);
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<ProjectDto>> CreateProject(CreateProjectDto createDto)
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
            var project = await _projectService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Update an existing project
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<ActionResult<ProjectDto>> UpdateProject(int id, UpdateProjectDto updateDto)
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
            var project = await _projectService.UpdateAsync(id, updateDto, userId);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Delete a project (archives if it has time entries)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<IActionResult> DeleteProject(int id)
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
        return NoContent();
    }

    /// <summary>
    /// Archive a project
    /// </summary>
    [HttpPost("{id}/archive")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<IActionResult> ArchiveProject(int id)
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
        return NoContent();
    }

    /// <summary>
    /// Unarchive a project
    /// </summary>
    [HttpPost("{id}/unarchive")]
    [Authorize(Policy = "ApiPolicy")]
    public async Task<IActionResult> UnarchiveProject(int id)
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
        return NoContent();
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}