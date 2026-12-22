namespace ClinicFlow.DTOs;

public class AccountReadDto
{
    public string Id { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string Role { get; set; } = null!;

    public int? DoctorId { get; set; }
}