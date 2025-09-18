using AS.TimeManager.Api.Models;
using System.Globalization;

namespace AS.TimeManager.Api.Services;

public interface ILocalizationService
{
    string FormatCurrency(decimal amount);
    string FormatCurrency(double amount);
    string FormatDate(DateTime date);
    string FormatTime(DateTime time);
    string FormatDateTime(DateTime dateTime);
    DateTime ToUserTime(DateTime utcTime);
    DateTime ToUtcTime(DateTime localTime);
    CultureInfo GetCurrentCulture();
    ApplicationUser? GetCurrentUser();
}

public class LocalizationService : ILocalizationService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LocalizationService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public ApplicationUser? GetCurrentUser()
    {
        return _httpContextAccessor.HttpContext?.Items["User"] as ApplicationUser;
    }

    public CultureInfo GetCurrentCulture()
    {
        return CultureInfo.CurrentCulture;
    }

    public string FormatCurrency(decimal amount)
    {
        return amount.ToString("C", GetCurrentCulture());
    }

    public string FormatCurrency(double amount)
    {
        return ((decimal)amount).ToString("C", GetCurrentCulture());
    }

    public string FormatDate(DateTime date)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            try
            {
                var userTime = ToUserTime(date);
                return userTime.ToString(user.DateFormat, GetCurrentCulture());
            }
            catch
            {
                // Fallback to default
            }
        }
        
        return date.ToString("d", GetCurrentCulture());
    }

    public string FormatTime(DateTime time)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            try
            {
                var userTime = ToUserTime(time);
                return userTime.ToString(user.TimeFormat, GetCurrentCulture());
            }
            catch
            {
                // Fallback to default
            }
        }
        
        return time.ToString("t", GetCurrentCulture());
    }

    public string FormatDateTime(DateTime dateTime)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            try
            {
                var userTime = ToUserTime(dateTime);
                return userTime.ToString($"{user.DateFormat} {user.TimeFormat}", GetCurrentCulture());
            }
            catch
            {
                // Fallback to default
            }
        }
        
        return dateTime.ToString("g", GetCurrentCulture());
    }

    public DateTime ToUserTime(DateTime utcTime)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            try
            {
                return user.ToUserTime(utcTime);
            }
            catch
            {
                // Fallback to UTC
            }
        }
        
        return utcTime;
    }

    public DateTime ToUtcTime(DateTime localTime)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            try
            {
                return user.ToUtcTime(localTime);
            }
            catch
            {
                // Fallback to assuming it's already UTC
            }
        }
        
        return localTime;
    }
}