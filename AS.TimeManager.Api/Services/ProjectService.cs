namespace AS.TimeManager.Api.Services;
using AS.TimeManager.Api.Data;
using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Models;
using AS.TimeManager.Api.Utilities;
using Microsoft.EntityFrameworkCore;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllAsync(string userId, bool includeArchived = false);
    Task<IEnumerable<ProjectSummaryDto>> GetSummariesAsync(string userId, bool includeArchived = false);
    Task<ProjectDto?> GetByIdAsync(int id, string userId);
    Task<ProjectDto> CreateAsync(CreateProjectDto createDto, string userId);
    Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto updateDto, string userId);
    Task<bool> DeleteAsync(int id, string userId);
    Task<bool> ArchiveAsync(int id, string userId);
    Task<bool> UnarchiveAsync(int id, string userId);
    Task<IEnumerable<ProjectDto>> GetActiveProjectsAsync(string userId);
}

public class ProjectService : IProjectService
{
    private readonly TimeManagerDbContext _context;

    public ProjectService(TimeManagerDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync(string userId, bool includeArchived = false)
    {
        var query = _context.Projects
            .Where(p => p.UserId == userId)
            .AsQueryable();

        if (!includeArchived)
        {
            query = query.Where(p => !p.IsArchived);
        }

        var projects = await query
            .OrderBy(p => p.Name)
            .ToListAsync();

        // Load time entries separately and calculate totals in memory
        var projectIds = projects.Select(p => p.Id).ToList();
        var timeEntries = await _context.TimeEntries
            .Where(te => projectIds.Contains(te.ProjectId ?? 0))
            .ToListAsync();

        return projects.Select(p => MapToDto(p, timeEntries.Where(te => te.ProjectId == p.Id)));
    }

    public async Task<IEnumerable<ProjectSummaryDto>> GetSummariesAsync(string userId, bool includeArchived = false)
    {
        var query = _context.Projects
            .Where(p => p.UserId == userId)
            .AsQueryable();

        if (!includeArchived)
        {
            query = query.Where(p => !p.IsArchived);
        }

        var projects = await query
            .OrderBy(p => p.Name)
            .ToListAsync();

        // Load time entries separately and calculate totals in memory
        var projectIds = projects.Select(p => p.Id).ToList();
        var timeEntries = await _context.TimeEntries
            .Where(te => projectIds.Contains(te.ProjectId ?? 0))
            .ToListAsync();

        return projects.Select(p =>
        {
            var projectTimeEntries = timeEntries.Where(te => te.ProjectId == p.Id);
            var totalMinutes = projectTimeEntries.Sum(te => DurationHelper.CalculateDurationInMinutes(te.StartTime, te.EndTime));

            return new ProjectSummaryDto
            {
                Id = p.Id,
                Name = p.Name,
                Color = p.Color,
                IsActive = p.IsActive,
                ClientName = p.ClientName,
                HourlyRate = p.HourlyRate,
                TotalHours = totalMinutes / 60.0,
                TimeEntriesCount = projectTimeEntries.Count()
            };
        });
    }

    public async Task<ProjectDto?> GetByIdAsync(int id, string userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            return null;

        var timeEntries = await _context.TimeEntries
            .Where(te => te.ProjectId == id)
            .ToListAsync();

        return MapToDto(project, timeEntries);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto createDto, string userId)
    {
        // Check for duplicate project code for this user
        if (!string.IsNullOrEmpty(createDto.ProjectCode))
        {
            var existingProject = await _context.Projects
                .FirstOrDefaultAsync(p => p.ProjectCode == createDto.ProjectCode && p.UserId == userId);
            if (existingProject != null)
            {
                throw new InvalidOperationException("A project with this project code already exists.");
            }
        }

        var project = new Project
        {
            Name = createDto.Name,
            Description = createDto.Description,
            Color = createDto.Color,
            StartDate = createDto.StartDate,
            EndDate = createDto.EndDate,
            ClientName = createDto.ClientName,
            ProjectCode = createDto.ProjectCode,
            EstimatedHours = createDto.EstimatedHours,
            HourlyRate = createDto.HourlyRate,
            UserId = userId,
            IsActive = true,
            IsArchived = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return MapToDto(project, new List<TimeEntry>());
    }

    public async Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto updateDto, string userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            return null;

        // Check for duplicate project code if being updated
        if (!string.IsNullOrEmpty(updateDto.ProjectCode) && updateDto.ProjectCode != project.ProjectCode)
        {
            var existingProject = await _context.Projects
                .FirstOrDefaultAsync(p => p.ProjectCode == updateDto.ProjectCode && p.UserId == userId && p.Id != id);
            if (existingProject != null)
            {
                throw new InvalidOperationException("A project with this project code already exists.");
            }
        }

        if (!string.IsNullOrEmpty(updateDto.Name))
            project.Name = updateDto.Name;

        if (updateDto.Description != null)
            project.Description = updateDto.Description;

        if (updateDto.Color != null)
            project.Color = updateDto.Color;

        if (updateDto.IsActive.HasValue)
            project.IsActive = updateDto.IsActive.Value;

        if (updateDto.StartDate.HasValue)
            project.StartDate = updateDto.StartDate.Value;

        if (updateDto.EndDate.HasValue)
            project.EndDate = updateDto.EndDate.Value;

        if (updateDto.ClientName != null)
            project.ClientName = updateDto.ClientName;

        if (updateDto.ProjectCode != null)
            project.ProjectCode = updateDto.ProjectCode;

        if (updateDto.EstimatedHours.HasValue)
            project.EstimatedHours = updateDto.EstimatedHours.Value;

        if (updateDto.HourlyRate.HasValue)
            project.HourlyRate = updateDto.HourlyRate.Value;

        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var timeEntries = await _context.TimeEntries
            .Where(te => te.ProjectId == id)
            .ToListAsync();

        return MapToDto(project, timeEntries);
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            return false;

        // Check if project has time entries
        var hasTimeEntries = await _context.TimeEntries
            .AnyAsync(te => te.ProjectId == id);

        if (hasTimeEntries)
        {
            // Instead of deleting, archive the project
            project.IsArchived = true;
            project.IsActive = false;
            project.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        else
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> ArchiveAsync(int id, string userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            return false;

        project.IsArchived = true;
        project.IsActive = false;
        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnarchiveAsync(int id, string userId)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            return false;

        project.IsArchived = false;
        project.IsActive = true;
        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ProjectDto>> GetActiveProjectsAsync(string userId)
    {
        var projects = await _context.Projects
            .Where(p => p.IsActive && !p.IsArchived && p.UserId == userId)
            .OrderBy(p => p.Name)
            .ToListAsync();

        var projectIds = projects.Select(p => p.Id).ToList();
        var timeEntries = await _context.TimeEntries
            .Where(te => projectIds.Contains(te.ProjectId ?? 0))
            .ToListAsync();

        return projects.Select(p => MapToDto(p, timeEntries.Where(te => te.ProjectId == p.Id)));
    }

    private static ProjectDto MapToDto(Project project, IEnumerable<TimeEntry> timeEntries)
    {
        var totalMinutes = timeEntries.Sum(te => DurationHelper.CalculateDurationInMinutes(te.StartTime, te.EndTime));

        return new ProjectDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            Color = project.Color,
            IsActive = project.IsActive,
            IsArchived = project.IsArchived,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            ClientName = project.ClientName,
            ProjectCode = project.ProjectCode,
            EstimatedHours = project.EstimatedHours,
            HourlyRate = project.HourlyRate,
            CreatedAt = project.CreatedAt,
            UpdatedAt = project.UpdatedAt,
            TimeEntriesCount = timeEntries.Count(),
            TotalHours = totalMinutes / 60.0
        };
    }
}