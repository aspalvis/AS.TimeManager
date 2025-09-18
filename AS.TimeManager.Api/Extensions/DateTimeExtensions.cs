namespace AS.TimeManager.Api.Extensions;
using AS.TimeManager.Api.Models;
using AS.TimeManager.Api.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

public static class DateTimeExtensions
{
    /// <summary>
    /// Formats a DateTime according to the user's locale and preferences
    /// </summary>
    public static string ToUserString(this DateTime dateTime, ApplicationUser? user, bool includeTime = true)
    {
        if (user == null)
            return dateTime.ToString();

        try
        {
            var userTime = user.ToUserTime(dateTime);
            var culture = user.CultureInfo;

            if (includeTime)
            {
                return userTime.ToString($"{user.DateFormat} {user.TimeFormat}", culture);
            }
            else
            {
                return userTime.ToString(user.DateFormat, culture);
            }
        }
        catch
        {
            // Fallback to default format if user settings are invalid
            return dateTime.ToString();
        }
    }

    /// <summary>
    /// Formats a decimal amount as currency according to the user's locale and currency preferences
    /// </summary>
    public static string ToCurrencyString(this decimal amount, ApplicationUser user)
    {
        if (user == null)
            return amount.ToString("C");

        try
        {
            return user.FormatCurrency(amount);
        }
        catch
        {
            // Fallback to default format if user settings are invalid
            return amount.ToString("C");
        }
    }

    /// <summary>
    /// Formats a decimal amount as currency using the current culture
    /// </summary>
    public static string ToCurrency(this decimal amount)
    {
        return amount.ToString("C", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Formats a double amount as currency using the current culture
    /// </summary>
    public static string ToCurrency(this double amount)
    {
        return ((decimal)amount).ToString("C", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Gets a list of common time zones for display in dropdowns
    /// </summary>
    public static IEnumerable<TimeZoneInfo> GetCommonTimeZones()
    {
        var commonTimeZoneIds = new[]
        {
            "UTC",
            "Eastern Standard Time",
            "Central Standard Time",
            "Mountain Standard Time",
            "Pacific Standard Time",
            "GMT Standard Time",
            "Central European Standard Time",
            "Tokyo Standard Time",
            "China Standard Time",
            "AUS Eastern Standard Time"
        };

        var commonTimeZones = new List<TimeZoneInfo>();

        foreach (var id in commonTimeZoneIds)
        {
            try
            {
                commonTimeZones.Add(TimeZoneInfo.FindSystemTimeZoneById(id));
            }
            catch
            {
                // Skip invalid time zone IDs
            }
        }

        return commonTimeZones;
    }
}

public static class RazorPageExtensions
{
    /// <summary>
    /// Gets the current user from HttpContext
    /// </summary>
    public static ApplicationUser? GetCurrentUser(this PageModel pageModel)
    {
        return pageModel.HttpContext.Items["User"] as ApplicationUser;
    }

    /// <summary>
    /// Gets the localization service from HttpContext
    /// </summary>
    public static ILocalizationService? GetLocalizationService(this PageModel pageModel)
    {
        return pageModel.HttpContext.RequestServices.GetService<ILocalizationService>();
    }

    /// <summary>
    /// Formats currency using the current user's preferences
    /// </summary>
    public static string FormatCurrency(this PageModel pageModel, decimal amount)
    {
        var locService = pageModel.GetLocalizationService();
        return locService?.FormatCurrency(amount) ?? amount.ToString("C");
    }

    /// <summary>
    /// Formats currency using the current user's preferences
    /// </summary>
    public static string FormatCurrency(this PageModel pageModel, double amount)
    {
        var locService = pageModel.GetLocalizationService();
        return locService?.FormatCurrency(amount) ?? amount.ToString("C");
    }

    /// <summary>
    /// Formats date using the current user's preferences
    /// </summary>
    public static string FormatDate(this PageModel pageModel, DateTime date)
    {
        var locService = pageModel.GetLocalizationService();
        return locService?.FormatDate(date) ?? date.ToString("d");
    }

    /// <summary>
    /// Formats time using the current user's preferences
    /// </summary>
    public static string FormatTime(this PageModel pageModel, DateTime time)
    {
        var locService = pageModel.GetLocalizationService();
        return locService?.FormatTime(time) ?? time.ToString("t");
    }

    /// <summary>
    /// Formats date and time using the current user's preferences
    /// </summary>
    public static string FormatDateTime(this PageModel pageModel, DateTime dateTime)
    {
        var locService = pageModel.GetLocalizationService();
        return locService?.FormatDateTime(dateTime) ?? dateTime.ToString("g");
    }
}