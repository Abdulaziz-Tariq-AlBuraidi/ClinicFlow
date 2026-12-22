using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ClinicFlow.Helpers;

namespace ClinicFlow.Models;

public class ClinicFlowContext : IdentityDbContext<AppUser>
{
    public DbSet<Appointment> Appointments { get; set; }

    public DbSet<Doctor> Doctors { get; set; }

    public DbSet<Patient> Patients { get; set; }

    public ClinicFlowContext(
        DbContextOptions<ClinicFlowContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Default Value
        modelBuilder.Entity<Appointment>()
            .Property(a => a.Status)
            .HasDefaultValue("Scheduled");

        // Indexes
        modelBuilder.Entity<Appointment>()
            .HasIndex(a => a.ScheduledAt);

        modelBuilder.Entity<Appointment>()
            .HasIndex(a => a.Status);

        // Doctor Relationship
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany()
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Patient Relationship
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany()
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // AppUser and Doctor Relationship
        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Doctor)
            .WithMany()
            .HasForeignKey(u => u.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Doctors Seed Data
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 101, Name = "Dr. Ahmed" },
            new Doctor { Id = 102, Name = "Dr. Khalid" },
            new Doctor { Id = 103, Name = "Dr. Omar" },
            new Doctor { Id = 104, Name = "Dr. Ali" }
        );

        // Patients Seed Data
        modelBuilder.Entity<Patient>().HasData(
            new Patient { Id = 1001, Name = "Mohammed" },
            new Patient { Id = 1002, Name = "Abdullah" },
            new Patient { Id = 1003, Name = "Fahad" },
            new Patient { Id = 1055, Name = "Saud" }
        );

        // Identity Roles Seed Data
        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "1",
                Name = AppRoles.APP_ADMIN.ToString(),
                NormalizedName = AppRoles.APP_ADMIN.ToString(),
                ConcurrencyStamp = "1"
            },
            new IdentityRole
            {
                Id = "2",
                Name = AppRoles.DOCTOR.ToString(),
                NormalizedName = AppRoles.DOCTOR.ToString(),
                ConcurrencyStamp = "2"
            },
            new IdentityRole
            {
                Id = "3",
                Name = AppRoles.FRONT_OFFICE.ToString(),
                NormalizedName = AppRoles.FRONT_OFFICE.ToString(),
                ConcurrencyStamp = "3"
            }
        );
    }
}