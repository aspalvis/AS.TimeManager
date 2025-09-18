using AS.TimeManager.Api.DTOs;
using AS.TimeManager.Api.Models;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

namespace AS.TimeManager.Api.Services;

public interface IProfileService
{
    Task<UserProfileDto?> GetProfileAsync(string userId);
    Task<UserProfileDto?> UpdateProfileAsync(string userId, UpdateProfileDto updateDto);
    Task<IdentityResult> ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto);
    Task<TwoFactorAuthDto> GetTwoFactorAuthStatusAsync(string userId);
    Task<EnableAuthenticatorDto?> GetEnableAuthenticatorAsync(string userId);
    Task<IdentityResult> EnableTwoFactorAsync(string userId, string code);
    Task<IdentityResult> DisableTwoFactorAsync(string userId);
    Task<string[]> GenerateRecoveryCodesAsync(string userId);
    IEnumerable<CultureInfo> GetAvailableLocales();
    IEnumerable<string> GetAvailableCurrencies();
    IEnumerable<TimeZoneInfo> GetAvailableTimeZones();
    IEnumerable<string> GetDateFormats();
    IEnumerable<string> GetTimeFormats();
}

public class ProfileService : IProfileService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ProfileService> _logger;

    public ProfileService(UserManager<ApplicationUser> userManager, ILogger<ProfileService> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<UserProfileDto?> GetProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return null;

        return new UserProfileDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Bio = user.Bio,
            JobTitle = user.JobTitle,
            Company = user.Company,
            Location = user.Location,
            PhoneNumber = user.PhoneNumber,
            PhoneNumber2 = user.PhoneNumber2,
            ProfilePictureUrl = user.ProfilePictureUrl,
            Locale = user.Locale,
            Currency = user.Currency,
            TimeZone = user.TimeZone,
            DateFormat = user.DateFormat,
            TimeFormat = user.TimeFormat,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            FullName = user.FullName,
            DisplayName = user.DisplayName
        };
    }

    public async Task<UserProfileDto?> UpdateProfileAsync(string userId, UpdateProfileDto updateDto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            _logger.LogWarning("User with ID {UserId} not found during profile update", userId);
            return null;
        }

        _logger.LogInformation("Updating profile for user {UserId}. Locale: {Locale}, Currency: {Currency}, TimeZone: {TimeZone}", 
            userId, updateDto.Locale, updateDto.Currency, updateDto.TimeZone);

        // Update basic profile information
        user.FirstName = updateDto.FirstName;
        user.LastName = updateDto.LastName;
        user.Bio = updateDto.Bio;
        user.JobTitle = updateDto.JobTitle;
        user.Company = updateDto.Company;
        user.Location = updateDto.Location;
        user.PhoneNumber = updateDto.PhoneNumber;
        user.PhoneNumber2 = updateDto.PhoneNumber2;
        user.ProfilePictureUrl = updateDto.ProfilePictureUrl;

        // Update localization settings
        user.Locale = updateDto.Locale;
        user.Currency = updateDto.Currency;
        user.TimeZone = updateDto.TimeZone;
        user.DateFormat = updateDto.DateFormat;
        user.TimeFormat = updateDto.TimeFormat;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            _logger.LogError("Failed to update user profile for {UserId}: {Errors}", userId, string.Join(", ", result.Errors.Select(e => e.Description)));
            return null;
        }

        _logger.LogInformation("Successfully updated profile for user {UserId}", userId);
        return await GetProfileAsync(userId);
    }

    public async Task<IdentityResult> ChangePasswordAsync(string userId, ChangePasswordDto changePasswordDto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found." });

        return await _userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
    }

    public async Task<TwoFactorAuthDto> GetTwoFactorAuthStatusAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return new TwoFactorAuthDto();

        var twoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
        var hasAuthenticator = await _userManager.GetAuthenticatorKeyAsync(user) != null;
        var recoveryCodesLeft = await _userManager.CountRecoveryCodesAsync(user);

        return new TwoFactorAuthDto
        {
            TwoFactorEnabled = twoFactorEnabled,
            HasAuthenticator = hasAuthenticator,
            RecoveryCodesLeft = recoveryCodesLeft,
            IsMachineRemembered = false // This feature requires SignInManager context
        };
    }

    public async Task<EnableAuthenticatorDto?> GetEnableAuthenticatorAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return null;

        var unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(unformattedKey))
        {
            await _userManager.ResetAuthenticatorKeyAsync(user);
            unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);
        }

        var sharedKey = FormatKey(unformattedKey!);
        var email = await _userManager.GetEmailAsync(user);
        var authenticatorUri = GenerateQrCodeUri(email!, unformattedKey!);

        return new EnableAuthenticatorDto
        {
            SharedKey = sharedKey,
            AuthenticatorUri = authenticatorUri,
            QrCodeUri = authenticatorUri
        };
    }

    public async Task<IdentityResult> EnableTwoFactorAsync(string userId, string code)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found." });

        var is2faTokenValid = await _userManager.VerifyTwoFactorTokenAsync(user, _userManager.Options.Tokens.AuthenticatorTokenProvider, code);
        if (!is2faTokenValid)
        {
            return IdentityResult.Failed(new IdentityError { Description = "Verification code is invalid." });
        }

        await _userManager.SetTwoFactorEnabledAsync(user, true);
        _logger.LogInformation("User with ID '{UserId}' has enabled 2FA with an authenticator app.", userId);

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DisableTwoFactorAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return IdentityResult.Failed(new IdentityError { Description = "User not found." });

        var disable2faResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
        if (!disable2faResult.Succeeded)
        {
            return disable2faResult;
        }

        _logger.LogInformation("User with ID '{UserId}' has disabled 2fa.", user.Id);
        return IdentityResult.Success;
    }

    public async Task<string[]> GenerateRecoveryCodesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return Array.Empty<string>();

        var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
        _logger.LogInformation("User with ID '{UserId}' has generated new 2FA recovery codes.", user.Id);

        return recoveryCodes?.ToArray() ?? Array.Empty<string>();
    }

    public IEnumerable<CultureInfo> GetAvailableLocales()
    {
        return new[]
        {
            new CultureInfo("en-US"), // English (United States)
            new CultureInfo("en-GB"), // English (United Kingdom)
            new CultureInfo("es-ES"), // Spanish (Spain)
            new CultureInfo("es-MX"), // Spanish (Mexico)
            new CultureInfo("fr-FR"), // French (France)
            new CultureInfo("fr-CA"), // French (Canada)
            new CultureInfo("de-DE"), // German (Germany)
            new CultureInfo("it-IT"), // Italian (Italy)
            new CultureInfo("pt-BR"), // Portuguese (Brazil)
            new CultureInfo("pt-PT"), // Portuguese (Portugal)
            new CultureInfo("nl-NL"), // Dutch (Netherlands)
            new CultureInfo("sv-SE"), // Swedish (Sweden)
            new CultureInfo("da-DK"), // Danish (Denmark)
            new CultureInfo("no-NO"), // Norwegian (Norway)
            new CultureInfo("fi-FI"), // Finnish (Finland)
            new CultureInfo("ru-RU"), // Russian (Russia)
            new CultureInfo("zh-CN"), // Chinese (Simplified)
            new CultureInfo("zh-TW"), // Chinese (Traditional)
            new CultureInfo("ja-JP"), // Japanese (Japan)
            new CultureInfo("ko-KR"), // Korean (South Korea)
            new CultureInfo("ar-SA"), // Arabic (Saudi Arabia)
            new CultureInfo("hi-IN"), // Hindi (India)
            new CultureInfo("th-TH"), // Thai (Thailand)
            new CultureInfo("vi-VN"), // Vietnamese (Vietnam)
        };
    }

    public IEnumerable<string> GetAvailableCurrencies()
    {
        return new[]
        {
            "USD", "EUR", "GBP", "JPY", "AUD", "CAD", "CHF", "CNY", "SEK", "NZD",
            "MXN", "SGD", "HKD", "NOK", "KRW", "TRY", "RUB", "INR", "BRL", "ZAR",
            "PLN", "CZK", "HUF", "ILS", "CLP", "PHP", "AED", "COP", "SAR", "MYR",
            "RON", "THB", "BGN", "HRK", "ISK", "DKK"
        };
    }

    public IEnumerable<TimeZoneInfo> GetAvailableTimeZones()
    {
        return TimeZoneInfo.GetSystemTimeZones().OrderBy(tz => tz.BaseUtcOffset);
    }

    public IEnumerable<string> GetDateFormats()
    {
        return new[]
        {
            "MM/dd/yyyy", "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "MM-dd-yyyy",
            "dd.MM.yyyy", "yyyy/MM/dd", "MMM dd, yyyy", "dd MMM yyyy", "MMMM dd, yyyy"
        };
    }

    public IEnumerable<string> GetTimeFormats()
    {
        return new[]
        {
            "HH:mm", "hh:mm tt", "HH:mm:ss", "hh:mm:ss tt"
        };
    }

    private static string FormatKey(string unformattedKey)
    {
        var result = string.Empty;
        int currentPosition = 0;
        while (currentPosition + 4 < unformattedKey.Length)
        {
            result += unformattedKey.Substring(currentPosition, 4) + " ";
            currentPosition += 4;
        }
        if (currentPosition < unformattedKey.Length)
        {
            result += unformattedKey.Substring(currentPosition);
        }

        return result.ToLowerInvariant();
    }

    private string GenerateQrCodeUri(string email, string unformattedKey)
    {
        const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";
        return string.Format(AuthenticatorUriFormat, "AS Time Manager", email, unformattedKey);
    }
}