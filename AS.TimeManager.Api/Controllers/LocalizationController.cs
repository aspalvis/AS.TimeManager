using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AS.TimeManager.Api.Services;
using System.Security.Claims;

namespace AS.TimeManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocalizationController : ControllerBase
{
    private readonly ILocalizationService _localizationService;

    public LocalizationController(ILocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    [HttpGet("settings")]
    [Authorize(Policy = "WebPolicy")]
    public IActionResult GetLocalizationSettings()
    {
        var user = _localizationService.GetCurrentUser();
        if (user == null)
        {
            return Ok(new
            {
                locale = "en-US",
                currency = "USD",
                currencySymbol = "$",
                timeZone = "UTC",
                dateFormat = "MM/dd/yyyy",
                timeFormat = "HH:mm"
            });
        }

        // Get currency symbol
        var culture = _localizationService.GetCurrentCulture();
        var currencySymbol = culture.NumberFormat.CurrencySymbol;

        return Ok(new
        {
            locale = user.Locale,
            currency = user.Currency,
            currencySymbol = currencySymbol,
            timeZone = user.TimeZone,
            dateFormat = user.DateFormat,
            timeFormat = user.TimeFormat
        });
    }

    [HttpPost("format-currency")]
    [Authorize(Policy = "WebPolicy")]
    public IActionResult FormatCurrency([FromBody] FormatCurrencyRequest request)
    {
        var formatted = _localizationService.FormatCurrency(request.Amount);
        return Ok(new { formatted });
    }

    [HttpPost("format-date")]
    [Authorize(Policy = "WebPolicy")]
    public IActionResult FormatDate([FromBody] FormatDateRequest request)
    {
        var formatted = _localizationService.FormatDateTime(request.Date);
        return Ok(new { formatted });
    }
}

public class FormatCurrencyRequest
{
    public decimal Amount { get; set; }
}

public class FormatDateRequest
{
    public DateTime Date { get; set; }
}