using System.ComponentModel.DataAnnotations;

namespace AS.TimeManager.Api.DTOs;

public class UserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Bio { get; set; }
    public string? JobTitle { get; set; }
    public string? Company { get; set; }
    public string? Location { get; set; }
    public string? PhoneNumber { get; set; }
    public string? PhoneNumber2 { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string Locale { get; set; } = "en-US";
    public string Currency { get; set; } = "USD";
    public string TimeZone { get; set; } = "UTC";
    public string DateFormat { get; set; } = "MM/dd/yyyy";
    public string TimeFormat { get; set; } = "HH:mm";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class UpdateProfileDto
{
    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(500)]
    public string? Bio { get; set; }

    [StringLength(100)]
    public string? JobTitle { get; set; }

    [StringLength(100)]
    public string? Company { get; set; }

    [StringLength(100)]
    public string? Location { get; set; }

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber2 { get; set; }

    [StringLength(500)]
    public string? ProfilePictureUrl { get; set; }

    [Required]
    [StringLength(10)]
    public string Locale { get; set; } = "en-US";

    [Required]
    [StringLength(10)]
    public string Currency { get; set; } = "USD";

    [Required]
    [StringLength(50)]
    public string TimeZone { get; set; } = "UTC";

    [Required]
    [StringLength(20)]
    public string DateFormat { get; set; } = "MM/dd/yyyy";

    [Required]
    [StringLength(20)]
    public string TimeFormat { get; set; } = "HH:mm";
}

public class TwoFactorAuthDto
{
    public bool TwoFactorEnabled { get; set; }
    public bool HasAuthenticator { get; set; }
    public int RecoveryCodesLeft { get; set; }
    public bool IsMachineRemembered { get; set; }
}

public class EnableAuthenticatorDto
{
    public string SharedKey { get; set; } = string.Empty;
    public string AuthenticatorUri { get; set; } = string.Empty;
    public string QrCodeUri { get; set; } = string.Empty;

    [Required]
    [StringLength(7, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
    [RegularExpression(@"[0-9]+", ErrorMessage = "The field Code must be a number.")]
    public string Code { get; set; } = string.Empty;
}