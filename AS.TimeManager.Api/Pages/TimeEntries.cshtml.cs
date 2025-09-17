namespace AS.TimeManager.Api.Pages;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

[Authorize(Policy = "WebPolicy")]
public class TimeEntriesModel : PageModel
{
    private readonly ITimeEntryService _timeEntryService;
    private readonly IProjectService _projectService;

    public TimeEntriesModel(ITimeEntryService timeEntryService, IProjectService projectService)
    {
        _timeEntryService = timeEntryService;
        _projectService = projectService;
    }

    public IEnumerable<TimeEntryDto> TimeEntries { get; set; } = new List<TimeEntryDto>();
    public IEnumerable<ProjectSummaryDto> Projects { get; set; } = new List<ProjectSummaryDto>();
    public TimeEntryDto? ActiveEntry { get; set; }
    public double TotalHours { get; set; }
    public decimal TotalEarnings { get; set; }

    public async Task OnGetAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return;

        // Get all time entries
        TimeEntries = await _timeEntryService.GetAllAsync(userId);

        // Get projects for filter dropdown
        Projects = await _projectService.GetSummariesAsync(userId);

        // Get active entry
        ActiveEntry = await _timeEntryService.GetActiveEntryAsync(userId);

        // Calculate total hours
        TotalHours = TimeEntries.Sum(e => e.DurationInMinutes) / 60.0;

        // Calculate total earnings
        TotalEarnings = TimeEntries.Sum(e => e.Earnings);
    }
}