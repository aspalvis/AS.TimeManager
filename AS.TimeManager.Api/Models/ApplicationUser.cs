namespace AS.TimeManager.Api.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // Localization and currency settings
    [StringLength(10)]
    public string Locale { get; set; } = "en-US";

    [StringLength(10)]
    public string Currency { get; set; } = "USD";

    [StringLength(50)]
    public string TimeZone { get; set; } = "UTC";

    [StringLength(20)]
    public string DateFormat { get; set; } = "MM/dd/yyyy";

    [StringLength(20)]
    public string TimeFormat { get; set; } = "HH:mm";

    // Profile picture
    [StringLength(500)]
    public string? ProfilePictureUrl { get; set; }

    // Additional profile information
    [StringLength(500)]
    public string? Bio { get; set; }

    [StringLength(100)]
    public string? JobTitle { get; set; }

    [StringLength(100)]
    public string? Company { get; set; }

    [StringLength(100)]
    public string? Location { get; set; }

    [StringLength(20)]
    public string? PhoneNumber2 { get; set; }

    // Navigation properties
    public virtual ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    /// <summary>
    /// Gets the full name of the user
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Gets the display name (FirstName or Email if FirstName is null)
    /// </summary>
    public string DisplayName => !string.IsNullOrEmpty(FirstName) ? FirstName : Email ?? UserName ?? "";

    /// <summary>
    /// Gets the culture info based on the user's locale
    /// </summary>
    public CultureInfo CultureInfo => new CultureInfo(Locale);

    /// <summary>
    /// Gets the time zone info based on the user's time zone setting
    /// </summary>
    public TimeZoneInfo TimeZoneInfo => TimeZoneInfo.FindSystemTimeZoneById(TimeZone);

    /// <summary>
    /// Converts UTC time to user's local time
    /// </summary>
    public DateTime ToUserTime(DateTime utcTime)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(utcTime, TimeZoneInfo);
    }

    /// <summary>
    /// Converts user's local time to UTC
    /// </summary>
    public DateTime ToUtcTime(DateTime localTime)
    {
        return TimeZoneInfo.ConvertTimeToUtc(localTime, TimeZoneInfo);
    }

    /// <summary>
    /// Formats currency according to user's locale and currency settings
    /// </summary>
    public string FormatCurrency(decimal amount)
    {
        var culture = new CultureInfo(Locale);
        return amount.ToString("C", culture);
    }

    /// <summary>
    /// Formats date according to user's preferences
    /// </summary>
    public string FormatDate(DateTime date)
    {
        var userTime = ToUserTime(date);
        return userTime.ToString(DateFormat, CultureInfo);
    }

    /// <summary>
    /// Formats time according to user's preferences
    /// </summary>
    public string FormatTime(DateTime time)
    {
        var userTime = ToUserTime(time);
        return userTime.ToString(TimeFormat, CultureInfo);
    }

    /// <summary>
    /// Formats date and time according to user's preferences
    /// </summary>
    public string FormatDateTime(DateTime dateTime)
    {
        var userTime = ToUserTime(dateTime);
        return userTime.ToString($"{DateFormat} {TimeFormat}", CultureInfo);
    }
}