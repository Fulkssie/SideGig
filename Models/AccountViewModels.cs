using System.ComponentModel.DataAnnotations;

namespace SideGig1stRev.Models;

/// <summary>
/// Data transfer object used to capture and validate user registration information.
/// </summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "A display name is required.")]
    [StringLength(80, ErrorMessage = "Display name cannot be longer than 80 characters.")]
    [Display(Name = "Display Name")]
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "An email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Passwords must be at least 8 characters long.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "University")]
    public int? UniversityId { get; set; }
}

/// <summary>
/// Data transfer object used to capture and validate user login attempts.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "An email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember Me")]
    public bool RememberMe { get; set; }

    /// <summary>
    /// The URL the user was trying to visit before being asked to log in.
    /// </summary>
    public string? ReturnUrl { get; set; }
}
