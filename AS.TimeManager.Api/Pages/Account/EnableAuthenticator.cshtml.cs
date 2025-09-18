using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AS.TimeManager.Api.Services;
using AS.TimeManager.Api.DTOs;
using System.Security.Claims;

namespace AS.TimeManager.Api.Pages.Account;

[Authorize(Policy = "WebPolicy")]
public class EnableAuthenticatorModel : PageModel
{
    private readonly IProfileService _profileService;
    private readonly ILogger<EnableAuthenticatorModel> _logger;

    public EnableAuthenticatorModel(IProfileService profileService, ILogger<EnableAuthenticatorModel> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    public string SharedKey { get; set; } = string.Empty;
    public string AuthenticatorUri { get; set; } = string.Empty;

    [BindProperty]
    public string Code { get; set; } = string.Empty;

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

    public async Task<IActionResult> OnPostAsync()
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
            var result = await _profileService.EnableTwoFactorAsync(userId, Code);
            if (result.Succeeded)
            {
                StatusMessage = "Two-factor authentication has been enabled successfully.";
                return RedirectToPage("/Account/ShowRecoveryCodes");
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
            _logger.LogError(ex, "Error enabling 2FA for user {UserId}", userId);
            ErrorMessage = "An error occurred while enabling two-factor authentication.";
        }

        await LoadDataAsync(userId);
        return Page();
    }

    private async Task LoadDataAsync(string userId)
    {
        var authenticatorData = await _profileService.GetEnableAuthenticatorAsync(userId);
        if (authenticatorData != null)
        {
            SharedKey = authenticatorData.SharedKey;
            AuthenticatorUri = authenticatorData.AuthenticatorUri;
        }
    }
}