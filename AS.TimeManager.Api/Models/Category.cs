namespace AS.TimeManager.Api.Models;
using System.ComponentModel.DataAnnotations;

public class Category : BaseEntity
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [StringLength(7)]
    public string? Color { get; set; } // Hex color code like #FF5733

    // Navigation property
    public virtual ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
}