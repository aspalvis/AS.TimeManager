using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AS.TimeManager.Api.Services;
using AS.TimeManager.Api.DTOs;
using System.Security.Claims;
using System.Globalization;

namespace AS.TimeManager.Api.Pages.Account;

[Authorize(Policy = "WebPolicy")]
public class ProfileModel : PageModel
{
    private readonly IProfileService _profileService;
    private readonly ILogger<ProfileModel> _logger;

    public ProfileModel(IProfileService profileService, ILogger<ProfileModel> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    [BindProperty]
    public UpdateProfileDto ProfileInput { get; set; } = new();

    [BindProperty]
    public ChangePasswordDto PasswordInput { get; set; } = new();

    public UserProfileDto? UserProfile { get; set; }
    public TwoFactorAuthDto TwoFactorAuth { get; set; } = new();
    public IEnumerable<CultureInfo> AvailableLocales { get; set; } = new List<CultureInfo>();
    public IEnumerable<string> AvailableCurrencies { get; set; } = new List<string>();
    public IEnumerable<TimeZoneInfo> AvailableTimeZones { get; set; } = new List<TimeZoneInfo>();
    public IEnumerable<string> DateFormats { get; set; } = new List<string>();
    public IEnumerable<string> TimeFormats { get; set; } = new List<string>();

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login");
        }

        await LoadDataAsync(userId);
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateProfileAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login");
        }

        if (!ModelState.IsValid)
        {
            await LoadDataAsync(userId);
            return Page();
        }

        try
        {
            var result = await _profileService.UpdateProfileAsync(userId, ProfileInput);
            if (result != null)
            {
                StatusMessage = "Your profile has been updated successfully.";
                return RedirectToPage();
            }
            else
            {
                ErrorMessage = "Failed to update profile. Please try again.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user profile for user {UserId}", userId);
            ErrorMessage = "An error occurred while updating your profile.";
        }

        await LoadDataAsync(userId);
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateLocalizationAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login");
        }

        // Load current profile data to preserve non-localization fields
        var currentProfile = await _profileService.GetProfileAsync(userId);
        if (currentProfile == null)
        {
            ErrorMessage = "Unable to load current profile data.";
            await LoadDataAsync(userId);
            return Page();
        }

        // Create update DTO with current profile data and new localization settings
        var updateDto = new UpdateProfileDto
        {
            FirstName = currentProfile.FirstName,
            LastName = currentProfile.LastName,
            Bio = currentProfile.Bio,
            JobTitle = currentProfile.JobTitle,
            Company = currentProfile.Company,
            Location = currentProfile.Location,
            PhoneNumber = currentProfile.PhoneNumber,
            PhoneNumber2 = currentProfile.PhoneNumber2,
            ProfilePictureUrl = currentProfile.ProfilePictureUrl,
            // Use the submitted localization values
            Locale = ProfileInput.Locale,
            Currency = ProfileInput.Currency,
            TimeZone = ProfileInput.TimeZone,
            DateFormat = ProfileInput.DateFormat,
            TimeFormat = ProfileInput.TimeFormat
        };

        // Validate localization settings
        if (string.IsNullOrEmpty(updateDto.Locale) || 
            string.IsNullOrEmpty(updateDto.Currency) || 
            string.IsNullOrEmpty(updateDto.TimeZone) ||
            string.IsNullOrEmpty(updateDto.DateFormat) ||
            string.IsNullOrEmpty(updateDto.TimeFormat))
        {
            ErrorMessage = "All localization fields are required.";
            await LoadDataAsync(userId);
            return Page();
        }

        try
        {
            var result = await _profileService.UpdateProfileAsync(userId, updateDto);
            if (result != null)
            {
                StatusMessage = "Your localization settings have been updated successfully.";
                return RedirectToPage();
            }
            else
            {
                ErrorMessage = "Failed to update localization settings. Please try again.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating localization settings for user {UserId}", userId);
            ErrorMessage = "An error occurred while updating your localization settings.";
        }

        await LoadDataAsync(userId);
        return Page();
    }

    public async Task<IActionResult> OnPostChangePasswordAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login");
        }

        if (!ModelState.IsValid)
        {
            await LoadDataAsync(userId);
            return Page();
        }

        try
        {
            var result = await _profileService.ChangePasswordAsync(userId, PasswordInput);
            if (result.Succeeded)
            {
                StatusMessage = "Your password has been changed successfully.";
                return RedirectToPage();
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", userId);
            ErrorMessage = "An error occurred while changing your password.";
        }

        await LoadDataAsync(userId);
        return Page();
    }

    public async Task<IActionResult> OnPostDisableTwoFactorAsync()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToPage("/Account/Login");
        }

        try
        {
            var result = await _profileService.DisableTwoFactorAsync(userId);
            if (result.Succeeded)
            {
                StatusMessage = "Two-factor authentication has been disabled.";
            }
            else
            {
                ErrorMessage = "Failed to disable two-factor authentication.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disabling 2FA for user {UserId}", userId);
            ErrorMessage = "An error occurred while disabling two-factor authentication.";
        }

        return RedirectToPage();
    }

    private async Task LoadDataAsync(string userId)
    {
        UserProfile = await _profileService.GetProfileAsync(userId);
        TwoFactorAuth = await _profileService.GetTwoFactorAuthStatusAsync(userId);
        AvailableLocales = _profileService.GetAvailableLocales();
        AvailableCurrencies = _profileService.GetAvailableCurrencies();
        AvailableTimeZones = _profileService.GetAvailableTimeZones();
        DateFormats = _profileService.GetDateFormats();
        TimeFormats = _profileService.GetTimeFormats();

        if (UserProfile != null)
        {
            ProfileInput.FirstName = UserProfile.FirstName;
            ProfileInput.LastName = UserProfile.LastName;
            ProfileInput.Bio = UserProfile.Bio;
            ProfileInput.JobTitle = UserProfile.JobTitle;
            ProfileInput.Company = UserProfile.Company;
            ProfileInput.Location = UserProfile.Location;
            ProfileInput.PhoneNumber = UserProfile.PhoneNumber;
            ProfileInput.PhoneNumber2 = UserProfile.PhoneNumber2;
            ProfileInput.ProfilePictureUrl = UserProfile.ProfilePictureUrl;
            ProfileInput.Locale = UserProfile.Locale;
            ProfileInput.Currency = UserProfile.Currency;
            ProfileInput.TimeZone = UserProfile.TimeZone;
            ProfileInput.DateFormat = UserProfile.DateFormat;
            ProfileInput.TimeFormat = UserProfile.TimeFormat;
        }
    }
}