namespace AS.TimeManager.Api.Pages;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

[Authorize(Policy = "WebPolicy")]
public class DashboardModel : PageModel
{
    private readonly ITimeEntryService _timeEntryService;
    private readonly IProjectService _projectService;

    public DashboardModel(ITimeEntryService timeEntryService, IProjectService projectService)
    {
        _timeEntryService = timeEntryService;
        _projectService = projectService;
    }

    public TimeEntryDto? ActiveEntry { get; set; }
    public IEnumerable<TimeEntryDto> RecentEntries { get; set; } = new List<TimeEntryDto>();
    public IEnumerable<ProjectSummaryDto> ProjectSummaries { get; set; } = new List<ProjectSummaryDto>();
    public double TodaysHours { get; set; }
    public double WeeksHours { get; set; }
    public double MonthsHours { get; set; }
    public decimal TodaysEarnings { get; set; }
    public decimal WeeksEarnings { get; set; }
    public decimal MonthsEarnings { get; set; }

    public async Task OnGetAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return;

        // Get active time entry
        ActiveEntry = await _timeEntryService.GetActiveEntryAsync(userId);

        // Get recent time entries (last 10)
        var allEntries = await _timeEntryService.GetAllAsync(userId);
        RecentEntries = allEntries.Take(10);

        // Get project summaries
        ProjectSummaries = await _projectService.GetSummariesAsync(userId);

        // Calculate time statistics
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var startOfMonth = new DateTime(today.Year, today.Month, 1);

        var todayEntries = await _timeEntryService.GetByDateRangeAsync(today, today.AddDays(1), userId);
        TodaysHours = todayEntries.Sum(e => e.DurationInMinutes) / 60.0;
        TodaysEarnings = todayEntries.Sum(e => e.Earnings);

        var weekEntries = await _timeEntryService.GetByDateRangeAsync(startOfWeek, today.AddDays(1), userId);
        WeeksHours = weekEntries.Sum(e => e.DurationInMinutes) / 60.0;
        WeeksEarnings = weekEntries.Sum(e => e.Earnings);

        var monthEntries = await _timeEntryService.GetByDateRangeAsync(startOfMonth, today.AddDays(1), userId);
        MonthsHours = monthEntries.Sum(e => e.DurationInMinutes) / 60.0;
        MonthsEarnings = monthEntries.Sum(e => e.Earnings);
    }
}