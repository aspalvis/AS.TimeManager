namespace AS.TimeManager.Api.DTOs;
using System.ComponentModel.DataAnnotations;

public class CreateTimeEntryDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    public int? ProjectId { get; set; }
}

public class UpdateTimeEntryDto
{
    [StringLength(200, MinimumLength = 1)]
    public string? Title { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    public int? ProjectId { get; set; }
}

public class TimeEntryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Category { get; set; }
    public bool IsActive { get; set; }
    public int? ProjectId { get; set; }
    public string? ProjectName { get; set; }
    public decimal? ProjectHourlyRate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public double DurationInMinutes { get; set; }
    public decimal Earnings => ProjectHourlyRate.HasValue ? (decimal)(DurationInMinutes / 60.0) * ProjectHourlyRate.Value : 0;
}

public class StartTimeEntryDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    public int? ProjectId { get; set; }
}

public class StopTimeEntryDto
{
    public DateTime? EndTime { get; set; } = DateTime.UtcNow;
}