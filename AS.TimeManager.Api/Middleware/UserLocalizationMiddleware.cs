using AS.TimeManager.Api.Models;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Security.Claims;

namespace AS.TimeManager.Api.Middleware;

public class UserLocalizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<UserLocalizationMiddleware> _logger;

    public UserLocalizationMiddleware(RequestDelegate next, ILogger<UserLocalizationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUser> userManager)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            try
            {
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        // Set the culture for this request
                        var culture = new CultureInfo(user.Locale);
                        
                        // For currency formatting, we need to override the currency symbol
                        // if the user has a different currency than the locale default
                        if (!string.IsNullOrEmpty(user.Currency) && user.Currency != culture.NumberFormat.CurrencySymbol)
                        {
                            culture = (CultureInfo)culture.Clone();
                            
                            // Map common currency codes to symbols
                            var currencySymbols = new Dictionary<string, string>
                            {
                                { "USD", "$" },
                                { "EUR", "€" },
                                { "GBP", "£" },
                                { "JPY", "¥" },
                                { "CAD", "C$" },
                                { "AUD", "A$" },
                                { "CHF", "CHF" },
                                { "CNY", "¥" },
                                { "SEK", "kr" },
                                { "NOK", "kr" },
                                { "DKK", "kr" },
                                { "PLN", "zł" },
                                { "CZK", "Kč" },
                                { "HUF", "Ft" },
                                { "RUB", "₽" },
                                { "INR", "₹" },
                                { "BRL", "R$" },
                                { "KRW", "₩" },
                                { "MXN", "$" },
                                { "ZAR", "R" },
                                { "SGD", "S$" },
                                { "HKD", "HK$" },
                                { "NZD", "NZ$" },
                                { "TRY", "₺" },
                                { "ILS", "₪" },
                                { "AED", "د.إ" },
                                { "SAR", "﷼" },
                                { "THB", "฿" },
                                { "MYR", "RM" },
                                { "PHP", "₱" },
                                { "VND", "₫" }
                            };

                            if (currencySymbols.TryGetValue(user.Currency, out var currencySymbol))
                            {
                                culture.NumberFormat.CurrencySymbol = currencySymbol;
                            }
                            else
                            {
                                culture.NumberFormat.CurrencySymbol = user.Currency;
                            }
                        }

                        CultureInfo.CurrentCulture = culture;
                        CultureInfo.CurrentUICulture = culture;

                        // Store user localization data in HttpContext for easy access
                        context.Items["UserLocale"] = user.Locale;
                        context.Items["UserCurrency"] = user.Currency;
                        context.Items["UserTimeZone"] = user.TimeZone;
                        context.Items["UserDateFormat"] = user.DateFormat;
                        context.Items["UserTimeFormat"] = user.TimeFormat;
                        context.Items["User"] = user;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to set user localization for user {UserId}", 
                    context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            }
        }

        await _next(context);
    }
}