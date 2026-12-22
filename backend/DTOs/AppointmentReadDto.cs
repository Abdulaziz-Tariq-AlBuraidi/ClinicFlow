namespace ClinicFlow.DTOs
{
    public class AppointmentReadDto
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = null!;

        public int PatientId { get; set; }

        public string PatientName { get; set; } = null!;

        public DateTime ScheduledAt { get; set; }

        public string Status { get; set; } = "Scheduled";

        public string AfterDays =>
            "After " + ((int)(ScheduledAt - DateTime.Now).TotalDays) + " days";
    }
}