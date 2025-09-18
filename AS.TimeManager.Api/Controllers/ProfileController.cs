using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AS.TimeManager.Api.Services;
using System.Security.Claims;

namespace AS.TimeManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ApiPolicy")]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IProfileService profileService, ILogger<ProfileController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var profile = await _profileService.GetProfileAsync(userId);
        if (profile == null)
        {
            return NotFound();
        }

        return Ok(profile);
    }

    [HttpGet("debug")]
    public async Task<IActionResult> GetProfileDebug()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized("User not found in claims");
        }

        var profile = await _profileService.GetProfileAsync(userId);
        if (profile == null)
        {
            return NotFound($"Profile not found for user {userId}");
        }

        // Return detailed profile information for debugging
        var debugInfo = new
        {
            UserId = userId,
            Profile = profile,
            LocalizationSettings = new
            {
                profile.Locale,
                profile.Currency,
                profile.TimeZone,
                profile.DateFormat,
                profile.TimeFormat
            },
            Timestamp = DateTime.UtcNow
        };

        return Ok(debugInfo);
    }
}