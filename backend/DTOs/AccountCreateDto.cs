using System.ComponentModel.DataAnnotations;
using ClinicFlow.Helpers;

namespace ClinicFlow.DTOs;

public class AccountCreateDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;

    [Required]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;

    [Phone]
    public string? PhoneNumber { get; set; }

    [Required]
    [EnumDataType(typeof(AppRoles))]
    public string Role { get; set; } = null!;

    public int? DoctorId { get; set; }
}