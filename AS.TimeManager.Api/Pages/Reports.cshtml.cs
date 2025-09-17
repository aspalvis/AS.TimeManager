namespace AS.TimeManager.Api.Pages;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

[Authorize(Policy = "WebPolicy")]
public class ReportsModel : PageModel
{
    private readonly ITimeEntryService _timeEntryService;
    private readonly IProjectService _projectService;

    public ReportsModel(ITimeEntryService timeEntryService, IProjectService projectService)
    {
        _timeEntryService = timeEntryService;
        _projectService = projectService;
    }

    public IEnumerable<TimeEntryDto> TimeEntries { get; set; } = new List<TimeEntryDto>();
    public IEnumerable<ProjectSummaryDto> Projects { get; set; } = new List<ProjectSummaryDto>();

    // Weekly report data
    public double[] WeeklyHours { get; set; } = new double[7];
    public string[] WeekDays { get; set; } = new string[7];

    // Category breakdown
    public Dictionary<string, double> CategoryHours { get; set; } = new();

    // Project breakdown
    public Dictionary<string, double> ProjectHours { get; set; } = new();

    public async Task OnGetAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return;

        // Default to current week if no dates provided
        if (!startDate.HasValue || !endDate.HasValue)
        {
            var today = DateTime.Today;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
            startDate = startOfWeek;
            endDate = startOfWeek.AddDays(6);
        }

        // Get data for the date range
        TimeEntries = await _timeEntryService.GetByDateRangeAsync(startDate.Value, endDate.Value.AddDays(1), userId);
        Projects = await _projectService.GetSummariesAsync(userId);

        // Calculate weekly hours
        for (int i = 0; i < 7; i++)
        {
            var dayDate = startDate.Value.AddDays(i);
            WeekDays[i] = dayDate.ToString("ddd MM/dd");
            WeeklyHours[i] = TimeEntries
                .Where(e => e.StartTime.Date == dayDate.Date)
                .Sum(e => e.DurationInMinutes) / 60.0;
        }

        // Calculate category breakdown
        CategoryHours = TimeEntries
            .Where(e => !string.IsNullOrEmpty(e.Category))
            .GroupBy(e => e.Category!)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.DurationInMinutes) / 60.0);

        // Add "No Category" if there are entries without categories
        var noCategoryHours = TimeEntries
            .Where(e => string.IsNullOrEmpty(e.Category))
            .Sum(e => e.DurationInMinutes) / 60.0;
        if (noCategoryHours > 0)
        {
            CategoryHours["No Category"] = noCategoryHours;
        }

        // Calculate project breakdown
        ProjectHours = TimeEntries
            .Where(e => !string.IsNullOrEmpty(e.ProjectName))
            .GroupBy(e => e.ProjectName!)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.DurationInMinutes) / 60.0);

        // Add "No Project" if there are entries without projects
        var noProjectHours = TimeEntries
            .Where(e => string.IsNullOrEmpty(e.ProjectName))
            .Sum(e => e.DurationInMinutes) / 60.0;
        if (noProjectHours > 0)
        {
            ProjectHours["No Project"] = noProjectHours;
        }
    }
}