using ClinicFlow.DTOs;

namespace ClinicFlow.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public int PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public DateTime ScheduledAt { get; set; }

        public string Status { get; set; } = "Scheduled";

        public AppointmentReadDto ToReadDto()
        {
            return new AppointmentReadDto
            {
                Id = Id,
                DoctorId = DoctorId,
                DoctorName = Doctor.Name,
                PatientId = PatientId,
                PatientName = Patient.Name,
                ScheduledAt = ScheduledAt,
                Status = Status
            };
        }
    }
}