namespace AS.TimeManager.Api.Models;
using System.ComponentModel.DataAnnotations;

public class TimeEntry : BaseEntity
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? Category { get; set; }

    public bool IsActive { get; set; }

    // Foreign key for Project
    public int? ProjectId { get; set; }

    // Navigation property
    public virtual Project? Project { get; set; }

    // Foreign key for User
    [Required]
    public string UserId { get; set; } = string.Empty;

    // Navigation property
    public virtual ApplicationUser User { get; set; } = default!;

    /// <summary>
    /// Calculates the duration of the time entry
    /// </summary>
    public TimeSpan Duration => EndTime?.Subtract(StartTime) ?? (IsActive ? DateTime.UtcNow.Subtract(StartTime) : TimeSpan.Zero);

    /// <summary>
    /// Gets the duration in total minutes
    /// </summary>
    public double DurationInMinutes => Duration.TotalMinutes;
}