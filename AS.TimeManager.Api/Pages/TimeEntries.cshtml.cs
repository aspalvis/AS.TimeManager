namespace AS.TimeManager.Api.Pages;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Services;
using AS.TimeManager.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

[Authorize(Policy = "WebPolicy")]
public class TimeEntriesModel : PageModel
{
    private readonly ITimeEntryService _timeEntryService;
    private readonly IProjectService _projectService;
    private readonly ILocalizationService _localizationService;

    public TimeEntriesModel(
        ITimeEntryService timeEntryService, 
        IProjectService projectService,
        ILocalizationService localizationService)
    {
        _timeEntryService = timeEntryService;
        _projectService = projectService;
        _localizationService = localizationService;
    }

    public IEnumerable<TimeEntryDto> TimeEntries { get; set; } = new List<TimeEntryDto>();
    public IEnumerable<ProjectSummaryDto> Projects { get; set; } = new List<ProjectSummaryDto>();
    public TimeEntryDto? ActiveEntry { get; set; }
    public double TotalHours { get; set; }
    public decimal TotalEarnings { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) 
        {
            ErrorMessage = "User not found. Please log in again.";
            return;
        }

        try
        {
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
        catch (Exception ex)
        {
            ErrorMessage = "An error occurred while loading time entries.";
            // Log the error (you might want to inject an ILogger)
            Console.WriteLine($"Error in TimeEntriesModel.OnGetAsync: {ex.Message}");
        }
    }

    /// <summary>
    /// Formats currency using the current user's preferences
    /// </summary>
    public string FormatCurrency(decimal amount)
    {
        return _localizationService.FormatCurrency(amount);
    }

    /// <summary>
    /// Formats currency using the current user's preferences
    /// </summary>
    public string FormatCurrency(double amount)
    {
        return _localizationService.FormatCurrency(amount);
    }

    /// <summary>
    /// Formats date using the current user's preferences
    /// </summary>
    public string FormatDate(DateTime date)
    {
        return _localizationService.FormatDate(date);
    }

    /// <summary>
    /// Formats time using the current user's preferences
    /// </summary>
    public string FormatTime(DateTime time)
    {
        return _localizationService.FormatTime(time);
    }

    /// <summary>
    /// Formats date and time using the current user's preferences
    /// </summary>
    public string FormatDateTime(DateTime dateTime)
    {
        return _localizationService.FormatDateTime(dateTime);
    }

    /// <summary>
    /// Gets filtered time entries based on project and date
    /// </summary>
    public async Task<IEnumerable<TimeEntryDto>> GetFilteredTimeEntriesAsync(int? projectId = null, DateTime? date = null)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return new List<TimeEntryDto>();

        var entries = await _timeEntryService.GetAllAsync(userId);

        if (projectId.HasValue)
        {
            entries = entries.Where(e => e.ProjectId == projectId.Value);
        }

        if (date.HasValue)
        {
            entries = entries.Where(e => e.StartTime.Date == date.Value.Date);
        }

        return entries;
    }

    /// <summary>
    /// Formats duration in a user-friendly way
    /// </summary>
    public string FormatDuration(double durationInMinutes)
    {
        if (durationInMinutes < 0) return "0h";
        
        var hours = durationInMinutes / 60.0;
        
        if (hours >= 1)
        {
            return $"{hours:F1}h";
        }
        else if (durationInMinutes >= 1)
        {
            return $"{Math.Round(durationInMinutes)}m";
        }
        else
        {
            return "0m";
        }
    }
}