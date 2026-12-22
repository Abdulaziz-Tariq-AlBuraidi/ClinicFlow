using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicFlow.DTOs;

public class AccountLoginDto
{
    [EmailAddress]
    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;
}