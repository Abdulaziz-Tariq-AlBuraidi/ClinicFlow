using System.ComponentModel.DataAnnotations;
using ClinicFlow.Models;
using ClinicFlow.Helpers;

namespace ClinicFlow.DTOs
{
    public class AppointmentCreateDto
    {
        [Range(100, int.MaxValue)]
        public int DoctorId { get; set; }

        [Range(1000, int.MaxValue)]
        public int PatientId { get; set; }

        [FutureDate(ErrorMessage = "Schedule date can't be a past date")]
        [BelowMaxDate]
        public DateTime ScheduledAt { get; set; }

        public Appointment ToModel()
        {
            return new Appointment
            {
                DoctorId = DoctorId,
                PatientId = PatientId,
                ScheduledAt = ScheduledAt,
                Status = "Scheduled"
            };
        }
    }
}