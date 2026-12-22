using System;

namespace ClinicFlow.DTOs;

public class AccountTokenDto
{
    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }
}