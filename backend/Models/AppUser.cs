using Microsoft.AspNetCore.Identity;

namespace ClinicFlow.Models;

public class AppUser : IdentityUser
{
    public int? DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    public string? PhotoFileName { get; set; }
}