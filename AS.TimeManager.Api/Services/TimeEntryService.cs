namespace AS.TimeManager.Api.Services;
using AS.TimeManager.Api.Data;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Models;
using AS.TimeManager.Api.Utilities;
using Microsoft.EntityFrameworkCore;

public interface ITimeEntryService
{
    Task<IEnumerable<TimeEntryDto>> GetAllAsync(string userId);
    Task<TimeEntryDto?> GetByIdAsync(int id, string userId);
    Task<TimeEntryDto> CreateAsync(CreateTimeEntryDto createDto, string userId);
    Task<TimeEntryDto?> UpdateAsync(int id, UpdateTimeEntryDto updateDto, string userId);
    Task<bool> DeleteAsync(int id, string userId);
    Task<TimeEntryDto?> StartTimerAsync(StartTimeEntryDto startDto, string userId);
    Task<TimeEntryDto?> StopTimerAsync(int id, StopTimeEntryDto? stopDto, string userId);
    Task<TimeEntryDto?> GetActiveEntryAsync(string userId);
    Task<IEnumerable<TimeEntryDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, string userId);
    Task<IEnumerable<TimeEntryDto>> GetByProjectAsync(int projectId, string userId);
}

public class TimeEntryService : ITimeEntryService
{
    private readonly TimeManagerDbContext _context;

    public TimeEntryService(TimeManagerDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TimeEntryDto>> GetAllAsync(string userId)
    {
        var timeEntries = await _context.TimeEntries
            .Include(te => te.Project)
            .Where(te => te.UserId == userId)
            .OrderByDescending(te => te.StartTime)
            .ToListAsync();

        return timeEntries.Select(te => MapToDto(te));
    }

    public async Task<TimeEntryDto?> GetByIdAsync(int id, string userId)
    {
        var timeEntry = await _context.TimeEntries
            .Include(te => te.Project)
            .FirstOrDefaultAsync(te => te.Id == id && te.UserId == userId);

        return timeEntry != null ? MapToDto(timeEntry) : null;
    }

    public async Task<TimeEntryDto> CreateAsync(CreateTimeEntryDto createDto, string userId)
    {
        // Validate project ownership if projectId is provided
        if (createDto.ProjectId.HasValue)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == createDto.ProjectId.Value && p.UserId == userId);
            if (project == null)
            {
                throw new UnauthorizedAccessException("Project not found or access denied.");
            }
        }

        // Stop any active timer before creating a new entry
        var activeEntry = await _context.TimeEntries
            .FirstOrDefaultAsync(te => te.IsActive && te.UserId == userId);

        if (activeEntry != null)
        {
            activeEntry.IsActive = false;
            activeEntry.EndTime = DateTime.UtcNow;
            activeEntry.UpdatedAt = DateTime.UtcNow;
        }

        var timeEntry = new TimeEntry
        {
            Title = createDto.Title,
            Description = createDto.Description,
            StartTime = createDto.StartTime,
            EndTime = createDto.EndTime,
            Category = createDto.Category,
            ProjectId = createDto.ProjectId,
            UserId = userId,
            IsActive = createDto.EndTime == null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.TimeEntries.Add(timeEntry);
        await _context.SaveChangesAsync();

        // Reload with Project to get the complete entity
        await _context.Entry(timeEntry)
            .Reference(te => te.Project)
            .LoadAsync();

        return MapToDto(timeEntry);
    }

    public async Task<TimeEntryDto?> UpdateAsync(int id, UpdateTimeEntryDto updateDto, string userId)
    {
        var timeEntry = await _context.TimeEntries
            .Include(te => te.Project)
            .FirstOrDefaultAsync(te => te.Id == id && te.UserId == userId);

        if (timeEntry == null)
            return null;

        // Validate project ownership if projectId is being updated
        if (updateDto.ProjectId.HasValue && updateDto.ProjectId.Value != timeEntry.ProjectId)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == updateDto.ProjectId.Value && p.UserId == userId);
            if (project == null)
            {
                throw new UnauthorizedAccessException("Project not found or access denied.");
            }
        }

        if (!string.IsNullOrEmpty(updateDto.Title))
            timeEntry.Title = updateDto.Title;

        if (updateDto.Description != null)
            timeEntry.Description = updateDto.Description;

        if (updateDto.StartTime.HasValue)
            timeEntry.StartTime = updateDto.StartTime.Value;

        if (updateDto.EndTime.HasValue)
        {
            timeEntry.EndTime = updateDto.EndTime.Value;
            timeEntry.IsActive = false;
        }

        if (updateDto.Category != null)
            timeEntry.Category = updateDto.Category;

        if (updateDto.ProjectId.HasValue)
            timeEntry.ProjectId = updateDto.ProjectId.Value;

        timeEntry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(timeEntry);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var timeEntry = await _context.TimeEntries
            .FirstOrDefaultAsync(te => te.Id == id && te.UserId == userId);

        if (timeEntry == null)
            return false;

        _context.TimeEntries.Remove(timeEntry);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<TimeEntryDto?> StartTimerAsync(StartTimeEntryDto startDto, string userId)
    {
        // Validate project ownership if projectId is provided
        if (startDto.ProjectId.HasValue)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == startDto.ProjectId.Value && p.UserId == userId);
            if (project == null)
            {
                throw new UnauthorizedAccessException("Project not found or access denied.");
            }
        }

        // Stop any active timer
        var activeEntry = await _context.TimeEntries
            .FirstOrDefaultAsync(te => te.IsActive && te.UserId == userId);

        if (activeEntry != null)
        {
            activeEntry.IsActive = false;
            activeEntry.EndTime = DateTime.UtcNow;
            activeEntry.UpdatedAt = DateTime.UtcNow;
        }

        var timeEntry = new TimeEntry
        {
            Title = startDto.Title,
            Description = startDto.Description,
            StartTime = DateTime.UtcNow,
            Category = startDto.Category,
            ProjectId = startDto.ProjectId,
            UserId = userId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.TimeEntries.Add(timeEntry);
        await _context.SaveChangesAsync();

        // Reload with Project
        await _context.Entry(timeEntry)
            .Reference(te => te.Project)
            .LoadAsync();

        return MapToDto(timeEntry);
    }

    public async Task<TimeEntryDto?> StopTimerAsync(int id, StopTimeEntryDto? stopDto, string userId)
    {
        var timeEntry = await _context.TimeEntries
            .Include(te => te.Project)
            .FirstOrDefaultAsync(te => te.Id == id && te.IsActive && te.UserId == userId);

        if (timeEntry == null)
            return null;

        timeEntry.EndTime = stopDto?.EndTime ?? DateTime.UtcNow;
        timeEntry.IsActive = false;
        timeEntry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(timeEntry);
    }

    public async Task<TimeEntryDto?> GetActiveEntryAsync(string userId)
    {
        var timeEntry = await _context.TimeEntries
            .Include(te => te.Project)
            .FirstOrDefaultAsync(te => te.IsActive && te.UserId == userId);

        return timeEntry != null ? MapToDto(timeEntry) : null;
    }

    public async Task<IEnumerable<TimeEntryDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, string userId)
    {
        var timeEntries = await _context.TimeEntries
            .Include(te => te.Project)
            .Where(te => te.StartTime >= startDate && te.StartTime <= endDate && te.UserId == userId)
            .OrderByDescending(te => te.StartTime)
            .ToListAsync();

        return timeEntries.Select(te => MapToDto(te));
    }

    public async Task<IEnumerable<TimeEntryDto>> GetByProjectAsync(int projectId, string userId)
    {
        // Validate project ownership
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId);
        if (project == null)
        {
            throw new UnauthorizedAccessException("Project not found or access denied.");
        }

        var timeEntries = await _context.TimeEntries
            .Include(te => te.Project)
            .Where(te => te.ProjectId == projectId && te.UserId == userId)
            .OrderByDescending(te => te.StartTime)
            .ToListAsync();

        return timeEntries.Select(te => MapToDto(te));
    }

    private static TimeEntryDto MapToDto(TimeEntry timeEntry)
    {
        var durationInMinutes = DurationHelper.CalculateDurationInMinutes(timeEntry.StartTime, timeEntry.EndTime);

        return new TimeEntryDto
        {
            Id = timeEntry.Id,
            Title = timeEntry.Title,
            Description = timeEntry.Description,
            StartTime = timeEntry.StartTime,
            EndTime = timeEntry.EndTime,
            Category = timeEntry.Category,
            IsActive = timeEntry.IsActive,
            ProjectId = timeEntry.ProjectId,
            ProjectName = timeEntry.Project?.Name,
            ProjectHourlyRate = timeEntry.Project?.HourlyRate,
            CreatedAt = timeEntry.CreatedAt,
            UpdatedAt = timeEntry.UpdatedAt,
            DurationInMinutes = durationInMinutes
        };
    }
}