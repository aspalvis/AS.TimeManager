namespace AS.TimeManager.Api.Pages;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

[Authorize(Policy = "WebPolicy")]
public class ProjectsModel : PageModel
{
    private readonly IProjectService _projectService;

    public ProjectsModel(IProjectService projectService)
    {
        _projectService = projectService;
    }

    public IEnumerable<ProjectDto> Projects { get; set; } = new List<ProjectDto>();
    public double TotalHours { get; set; }
    public int ActiveProjectsCount { get; set; }
    public int ArchivedProjectsCount { get; set; }

    public async Task OnGetAsync(bool includeArchived = false)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return;

        // Get all projects
        Projects = await _projectService.GetAllAsync(userId, includeArchived);

        // Calculate statistics
        TotalHours = Projects.Sum(p => p.TotalHours);
        ActiveProjectsCount = Projects.Count(p => p.IsActive && !p.IsArchived);
        ArchivedProjectsCount = Projects.Count(p => p.IsArchived);
    }
}