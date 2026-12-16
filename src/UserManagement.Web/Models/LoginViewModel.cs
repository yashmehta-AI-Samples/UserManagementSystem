using System.ComponentModel.DataAnnotations;

namespace UserManagement.Web.Models;

/// <summary>
/// Values posted by the login form.
/// </summary>
/// <remarks>Created: 2026-12-15</remarks>
public class LoginViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}
