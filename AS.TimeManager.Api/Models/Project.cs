namespace AS.TimeManager.Api.Models;
using System.ComponentModel.DataAnnotations;

public class Project : BaseEntity
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(7)]
    public string? Color { get; set; } // Hex color code like #FF5733

    public bool IsActive { get; set; } = true;

    public bool IsArchived { get; set; } = false;

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    // Foreign key for User (project owner)
    [Required]
    public string UserId { get; set; } = string.Empty;

    // Navigation property
    public virtual ApplicationUser User { get; set; } = default!;

    // Navigation properties
    public virtual ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();

    // Client/Customer information (optional)
    [StringLength(200)]
    public string? ClientName { get; set; }

    [StringLength(100)]
    public string? ProjectCode { get; set; }

    // Budget tracking (optional)
    public decimal? EstimatedHours { get; set; }

    public decimal? HourlyRate { get; set; }
}