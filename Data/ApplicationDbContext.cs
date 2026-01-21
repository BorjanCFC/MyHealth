using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyHealth.Models;

namespace MyHealth.Data;

public sealed class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.Doctor)
            .WithMany()
            .HasForeignKey(u => u.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.Patient)
            .WithMany()
            .HasForeignKey(u => u.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId);

        modelBuilder.Entity<Diagnosis>()
            .HasOne(d => d.Appointment)
            .WithMany(a => a.Diagnoses)
            .HasForeignKey(d => d.AppointmentId);

        modelBuilder.Entity<Doctor>().HasData(
            new Doctor
            {
                Id = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "john.smith@myhealth.local",
                PhoneNumber = "555-1001",
                Specialization = "Cardiology",
                YearsOfExperience = 12,
                DepartmentInfo = "Cardiology",
                LicenseNumber = "LIC-1001",
                DateOfBirth = new DateOnly(1982, 2, 14),
                Gender = "Male",
            },
            new Doctor
            {
                Id = 2,
                FirstName = "Anna",
                LastName = "Petrova",
                Email = "anna.petrova@myhealth.local",
                PhoneNumber = "555-1002",
                Specialization = "Dermatology",
                YearsOfExperience = 8,
                DepartmentInfo = "Dermatology",
                LicenseNumber = "LIC-1002",
                DateOfBirth = new DateOnly(1987, 6, 9),
                Gender = "Female",
            },
            new Doctor
            {
                Id = 3,
                FirstName = "Marko",
                LastName = "Ivanov",
                Email = "marko.ivanov@myhealth.local",
                PhoneNumber = "555-1003",
                Specialization = "Neurology",
                YearsOfExperience = 15,
                DepartmentInfo = "Neurology",
                LicenseNumber = "LIC-1003",
                DateOfBirth = new DateOnly(1979, 11, 21),
                Gender = "Male",
            },
            new Doctor
            {
                Id = 4,
                FirstName = "Elena",
                LastName = "Garcia",
                Email = "elena.garcia@myhealth.local",
                PhoneNumber = "555-1004",
                Specialization = "Pediatrics",
                YearsOfExperience = 10,
                DepartmentInfo = "Pediatrics",
                LicenseNumber = "LIC-1004",
                DateOfBirth = new DateOnly(1985, 4, 2),
                Gender = "Female",
            },
            new Doctor
            {
                Id = 5,
                FirstName = "David",
                LastName = "Brown",
                Email = "david.brown@myhealth.local",
                PhoneNumber = "555-1005",
                Specialization = "Orthopedics",
                YearsOfExperience = 18,
                DepartmentInfo = "Orthopedics",
                LicenseNumber = "LIC-1005",
                DateOfBirth = new DateOnly(1976, 8, 30),
                Gender = "Male",
            },
            // Seed: Dr. Nikola Nikolovski (example from your screenshot)
            new Doctor
            {
                Id = 6,
                FirstName = "Nikola",
                LastName = "Nikolovski",
                Email = "nikola@rsweb.com",
                PhoneNumber = "123412342",
                Specialization = "Gastroenterohepatology",
                YearsOfExperience = 12,
                DepartmentInfo = "Gastroenterohepatology",
                LicenseNumber = "MED-12314",
                DateOfBirth = new DateOnly(1988, 3, 18),
                Gender = "Male",
            });

        modelBuilder.Entity<Patient>().HasData(
            new Patient
            {
                Id = 1,
                FirstName = "Sara",
                LastName = "Johnson",
                Email = "sara.johnson@myhealth.local",
                PhoneNumber = "555-2001",
                Address = "101 Main St",
                Allergies = "Penicillin",
                BloodType = "O+",
                PersonalIdNumber = "PID-2001",
                DateOfBirth = new DateOnly(1996, 1, 7),
                Gender = "Female",
            },
            new Patient
            {
                Id = 2,
                FirstName = "Peter",
                LastName = "Miller",
                Email = "peter.miller@myhealth.local",
                PhoneNumber = "555-2002",
                Address = "202 Oak Ave",
                Allergies = "None",
                BloodType = "A+",
                PersonalIdNumber = "PID-2002",
                DateOfBirth = new DateOnly(1991, 9, 12),
                Gender = "Male",
            },
            new Patient
            {
                Id = 3,
                FirstName = "Mila",
                LastName = "Stojanovska",
                Email = "mila.stojanovska@myhealth.local",
                PhoneNumber = "555-2003",
                Address = "303 Pine Rd",
                Allergies = "Peanuts",
                BloodType = "B+",
                PersonalIdNumber = "PID-2003",
                DateOfBirth = new DateOnly(1999, 3, 28),
                Gender = "Female",
            },
            new Patient
            {
                Id = 4,
                FirstName = "Alex",
                LastName = "Kolev",
                Email = "alex.kolev@myhealth.local",
                PhoneNumber = "555-2004",
                Address = "404 Maple Blvd",
                Allergies = "Dust",
                BloodType = "AB-",
                PersonalIdNumber = "PID-2004",
                DateOfBirth = new DateOnly(1988, 12, 5),
                Gender = "Male",
            },
            new Patient
            {
                Id = 5,
                FirstName = "Nina",
                LastName = "Dimitrova",
                Email = "nina.dimitrova@myhealth.local",
                PhoneNumber = "555-2005",
                Address = "505 Cedar Ln",
                Allergies = "Latex",
                BloodType = "O-",
                PersonalIdNumber = "PID-2005",
                DateOfBirth = new DateOnly(1994, 7, 19),
                Gender = "Female",
            },
            // Extra patient(s) for Nikola's appointments
            new Patient
            {
                Id = 6,
                FirstName = "Borjan",
                LastName = "Petrevski",
                Email = "borjan.petrevski@myhealth.local",
                PhoneNumber = "555-2010",
                Address = "12 Vardar St",
                Allergies = "None",
                BloodType = "A-",
                PersonalIdNumber = "PID-2010",
                DateOfBirth = new DateOnly(1995, 5, 10),
                Gender = "Male",
            },
            new Patient
            {
                Id = 7,
                FirstName = "Elena",
                LastName = "Trajkovska",
                Email = "elena.trajkovska@myhealth.local",
                PhoneNumber = "555-2011",
                Address = "88 Ilinden Blvd",
                Allergies = "Gluten",
                BloodType = "O+",
                PersonalIdNumber = "PID-2011",
                DateOfBirth = new DateOnly(1992, 11, 2),
                Gender = "Female",
            });

        modelBuilder.Entity<Appointment>().HasData(
            new Appointment
            {
                Id = 1,
                DoctorId = 1,
                PatientId = 1,
                AppointmentDate = new DateTime(2026, 2, 1, 9, 0, 0, DateTimeKind.Utc),
                Status = "Scheduled",
            },
            new Appointment
            {
                Id = 2,
                DoctorId = 2,
                PatientId = 2,
                AppointmentDate = new DateTime(2026, 2, 2, 10, 30, 0, DateTimeKind.Utc),
                Status = "Scheduled",
            },
            new Appointment
            {
                Id = 3,
                DoctorId = 3,
                PatientId = 3,
                AppointmentDate = new DateTime(2026, 2, 3, 13, 15, 0, DateTimeKind.Utc),
                Status = "Completed",
            },
            new Appointment
            {
                Id = 4,
                DoctorId = 4,
                PatientId = 4,
                AppointmentDate = new DateTime(2026, 2, 4, 15, 0, 0, DateTimeKind.Utc),
                Status = "Cancelled",
            },
            new Appointment
            {
                Id = 5,
                DoctorId = 5,
                PatientId = 5,
                AppointmentDate = new DateTime(2026, 2, 5, 8, 45, 0, DateTimeKind.Utc),
                Status = "Scheduled",
            },

            // --- Nikola (DoctorId = 6) appointments: scheduled + finished ---
            new Appointment
            {
                Id = 6,
                DoctorId = 6,
                PatientId = 6,
                AppointmentDate = new DateTime(2026, 2, 10, 9, 0, 0, DateTimeKind.Utc),
                Status = "Scheduled",
            },
            new Appointment
            {
                Id = 7,
                DoctorId = 6,
                PatientId = 7,
                AppointmentDate = new DateTime(2026, 2, 12, 14, 30, 0, DateTimeKind.Utc),
                Status = "Scheduled",
            },
            new Appointment
            {
                Id = 8,
                DoctorId = 6,
                PatientId = 6,
                AppointmentDate = new DateTime(2026, 1, 15, 11, 0, 0, DateTimeKind.Utc),
                Status = "Completed",
            },
            new Appointment
            {
                Id = 9,
                DoctorId = 6,
                PatientId = 7,
                AppointmentDate = new DateTime(2026, 1, 20, 16, 15, 0, DateTimeKind.Utc),
                Status = "Completed",
            },
            new Appointment
            {
                Id = 10,
                DoctorId = 6,
                PatientId = 6,
                AppointmentDate = new DateTime(2026, 1, 25, 10, 45, 0, DateTimeKind.Utc),
                Status = "Cancelled",
            });

        modelBuilder.Entity<Diagnosis>().HasData(
            new Diagnosis
            {
                Id = 1,
                AppointmentId = 1,
                Description = "Routine check-up. No issues detected.",
                CreatedAt = new DateTime(2026, 2, 1, 9, 30, 0, DateTimeKind.Utc),
            },
            new Diagnosis
            {
                Id = 2,
                AppointmentId = 2,
                Description = "Mild dermatitis. Prescribed topical treatment.",
                CreatedAt = new DateTime(2026, 2, 2, 10, 45, 0, DateTimeKind.Utc),
            },
            new Diagnosis
            {
                Id = 3,
                AppointmentId = 3,
                Description = "Migraine symptoms. Recommended lifestyle changes and medication.",
                CreatedAt = new DateTime(2026, 2, 3, 13, 45, 0, DateTimeKind.Utc),
            },
            new Diagnosis
            {
                Id = 4,
                AppointmentId = 4,
                Description = "Appointment cancelled by patient.",
                CreatedAt = new DateTime(2026, 2, 4, 12, 0, 0, DateTimeKind.Utc),
            },
            new Diagnosis
            {
                Id = 5,
                AppointmentId = 5,
                Description = "Knee pain evaluation. Suggested imaging and rest.",
                CreatedAt = new DateTime(2026, 2, 5, 9, 10, 0, DateTimeKind.Utc),
            },

            // --- Nikola appointment diagnoses (for finished appointments only) ---
            new Diagnosis
            {
                Id = 6,
                AppointmentId = 8,
                Description = "Gastrointestinal evaluation.\nSymptoms: abdominal pain and bloating.\nPlan: blood tests, ultrasound, and diet adjustments.",
                CreatedAt = new DateTime(2026, 1, 15, 11, 35, 0, DateTimeKind.Utc),
            },
            new Diagnosis
            {
                Id = 7,
                AppointmentId = 8,
                Description = "Follow-up note: labs within normal range.\nRecommend probiotics and low FODMAP diet for 2 weeks.",
                CreatedAt = new DateTime(2026, 1, 16, 9, 20, 0, DateTimeKind.Utc),
            },
            new Diagnosis
            {
                Id = 8,
                AppointmentId = 9,
                Description = "Gluten sensitivity suspected.\nAdvised strict gluten-free diet and symptom tracking.\nPrescribed vitamin D supplementation.",
                CreatedAt = new DateTime(2026, 1, 20, 16, 40, 0, DateTimeKind.Utc),
            },
            new Diagnosis
            {
                Id = 9,
                AppointmentId = 10,
                Description = "Cancelled appointment.\nNo diagnosis recorded due to cancellation.",
                CreatedAt = new DateTime(2026, 1, 25, 8, 0, 0, DateTimeKind.Utc),
            });
    }
}