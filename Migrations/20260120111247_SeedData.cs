using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyHealth.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "DateOfBirth", "DepartmentInfo", "Email", "FirstName", "Gender", "LastName", "LicenseNumber", "PhoneNumber", "Specialization", "YearsOfExperience" },
                values: new object[,]
                {
                    { 1, new DateOnly(1982, 2, 14), "Cardiology", "john.smith@myhealth.local", "John", "Male", "Smith", "LIC-1001", "555-1001", "Cardiology", 12 },
                    { 2, new DateOnly(1987, 6, 9), "Dermatology", "anna.petrova@myhealth.local", "Anna", "Female", "Petrova", "LIC-1002", "555-1002", "Dermatology", 8 },
                    { 3, new DateOnly(1979, 11, 21), "Neurology", "marko.ivanov@myhealth.local", "Marko", "Male", "Ivanov", "LIC-1003", "555-1003", "Neurology", 15 },
                    { 4, new DateOnly(1985, 4, 2), "Pediatrics", "elena.garcia@myhealth.local", "Elena", "Female", "Garcia", "LIC-1004", "555-1004", "Pediatrics", 10 },
                    { 5, new DateOnly(1976, 8, 30), "Orthopedics", "david.brown@myhealth.local", "David", "Male", "Brown", "LIC-1005", "555-1005", "Orthopedics", 18 }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "Address", "Allergies", "BloodType", "DateOfBirth", "Email", "FirstName", "Gender", "LastName", "PersonalIdNumber", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "101 Main St", "Penicillin", "O+", new DateOnly(1996, 1, 7), "sara.johnson@myhealth.local", "Sara", "Female", "Johnson", "PID-2001", "555-2001" },
                    { 2, "202 Oak Ave", "None", "A+", new DateOnly(1991, 9, 12), "peter.miller@myhealth.local", "Peter", "Male", "Miller", "PID-2002", "555-2002" },
                    { 3, "303 Pine Rd", "Peanuts", "B+", new DateOnly(1999, 3, 28), "mila.stojanovska@myhealth.local", "Mila", "Female", "Stojanovska", "PID-2003", "555-2003" },
                    { 4, "404 Maple Blvd", "Dust", "AB-", new DateOnly(1988, 12, 5), "alex.kolev@myhealth.local", "Alex", "Male", "Kolev", "PID-2004", "555-2004" },
                    { 5, "505 Cedar Ln", "Latex", "O-", new DateOnly(1994, 7, 19), "nina.dimitrova@myhealth.local", "Nina", "Female", "Dimitrova", "PID-2005", "555-2005" }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "AppointmentDate", "DoctorId", "PatientId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1, 1, "Scheduled" },
                    { 2, new DateTime(2026, 2, 2, 10, 30, 0, 0, DateTimeKind.Utc), 2, 2, "Scheduled" },
                    { 3, new DateTime(2026, 2, 3, 13, 15, 0, 0, DateTimeKind.Utc), 3, 3, "Completed" },
                    { 4, new DateTime(2026, 2, 4, 15, 0, 0, 0, DateTimeKind.Utc), 4, 4, "Cancelled" },
                    { 5, new DateTime(2026, 2, 5, 8, 45, 0, 0, DateTimeKind.Utc), 5, 5, "Scheduled" }
                });

            migrationBuilder.InsertData(
                table: "Diagnoses",
                columns: new[] { "Id", "AppointmentId", "CreatedAt", "Description" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 2, 1, 9, 30, 0, 0, DateTimeKind.Utc), "Routine check-up. No issues detected." },
                    { 2, 2, new DateTime(2026, 2, 2, 10, 45, 0, 0, DateTimeKind.Utc), "Mild dermatitis. Prescribed topical treatment." },
                    { 3, 3, new DateTime(2026, 2, 3, 13, 45, 0, 0, DateTimeKind.Utc), "Migraine symptoms. Recommended lifestyle changes and medication." },
                    { 4, 4, new DateTime(2026, 2, 4, 12, 0, 0, 0, DateTimeKind.Utc), "Appointment cancelled by patient." },
                    { 5, 5, new DateTime(2026, 2, 5, 9, 10, 0, 0, DateTimeKind.Utc), "Knee pain evaluation. Suggested imaging and rest." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
