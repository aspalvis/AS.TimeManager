namespace AS.TimeManager.Api.Utilities;

public static class DurationHelper
{
    /// <summary>
    /// Formats duration in minutes to a human-readable string
    /// </summary>
    /// <param name="durationInMinutes">Duration in minutes</param>
    /// <returns>Formatted duration string (e.g., "2.5h", "45m", "0h")</returns>
    public static string FormatDuration(double durationInMinutes)
    {
        if (durationInMinutes < 0)
            return "0h";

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

    /// <summary>
    /// Formats duration in minutes to hours with 1 decimal place
    /// </summary>
    /// <param name="durationInMinutes">Duration in minutes</param>
    /// <returns>Hours as string with 1 decimal place (e.g., "2.5h")</returns>
    public static string FormatHours(double durationInMinutes)
    {
        var hours = Math.Max(0, durationInMinutes / 60.0);
        return $"{hours:F1}h";
    }

    /// <summary>
    /// Calculates duration in minutes between two DateTime values
    /// </summary>
    /// <param name="startTime">Start time</param>
    /// <param name="endTime">End time (use current time if null)</param>
    /// <returns>Duration in minutes</returns>
    public static double CalculateDurationInMinutes(DateTime startTime, DateTime? endTime = null)
    {
        var actualEndTime = endTime ?? DateTime.UtcNow;
        return Math.Max(0, (actualEndTime - startTime).TotalMinutes);
    }

    /// <summary>
    /// Formats a TimeSpan to a readable duration string
    /// </summary>
    /// <param name="timeSpan">TimeSpan to format</param>
    /// <returns>Formatted duration string</returns>
    public static string FormatTimeSpan(TimeSpan timeSpan)
    {
        if (timeSpan.TotalMinutes < 0)
            return "0h";

        return FormatDuration(timeSpan.TotalMinutes);
    }
}