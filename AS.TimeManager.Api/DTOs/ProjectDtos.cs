namespace AS.TimeManager.Api.DTOs;
using System.ComponentModel.DataAnnotations;

public class CreateProjectDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(7)]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex color code (e.g., #FF5733)")]
    public string? Color { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [StringLength(200)]
    public string? ClientName { get; set; }

    [StringLength(100)]
    public string? ProjectCode { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Estimated hours must be a positive number")]
    public decimal? EstimatedHours { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Hourly rate must be a positive number")]
    public decimal? HourlyRate { get; set; }
}

public class UpdateProjectDto
{
    [StringLength(200, MinimumLength = 1)]
    public string? Name { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(7)]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a valid hex color code (e.g., #FF5733)")]
    public string? Color { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [StringLength(200)]
    public string? ClientName { get; set; }

    [StringLength(100)]
    public string? ProjectCode { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Estimated hours must be a positive number")]
    public decimal? EstimatedHours { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Hourly rate must be a positive number")]
    public decimal? HourlyRate { get; set; }
}

public class ProjectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Color { get; set; }
    public bool IsActive { get; set; }
    public bool IsArchived { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? ClientName { get; set; }
    public string? ProjectCode { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? HourlyRate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int TimeEntriesCount { get; set; }
    public double TotalHours { get; set; }
    public decimal TotalEarnings => HourlyRate.HasValue ? (decimal)TotalHours * HourlyRate.Value : 0;
}

public class ProjectSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Color { get; set; }
    public bool IsActive { get; set; }
    public string? ClientName { get; set; }
    public decimal? HourlyRate { get; set; }
    public double TotalHours { get; set; }
    public int TimeEntriesCount { get; set; }
    public decimal TotalEarnings => HourlyRate.HasValue ? (decimal)TotalHours * HourlyRate.Value : 0;
}