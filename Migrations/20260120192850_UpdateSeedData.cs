using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyHealth.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Doctor: Nikola (Id=100)
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "DateOfBirth", "DepartmentInfo", "Email", "FirstName", "Gender", "LastName", "LicenseNumber", "PhoneNumber", "ProfileImagePath", "Specialization", "YearsOfExperience" },
                values: new object[] { 100, new DateOnly(1988, 3, 18), "Gastroenterohepatology", "nikola@rsweb.com", "Nikola", "Male", "Nikolovski", "MED-12314", "123412342", null, "Gastroenterohepatology", 12 });

            // Patients: Borjan (Id=100) and Elena (Id=101)
            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "Address", "Allergies", "BloodType", "DateOfBirth", "Email", "FirstName", "Gender", "LastName", "PersonalIdNumber", "PhoneNumber", "ProfileImagePath" },
                values: new object[,]
                {
                    { 100, "12 Vardar St", "None", "A-", new DateOnly(1995, 5, 10), "borjan.petrevski@myhealth.local", "Borjan", "Male", "Petrevski", "PID-2010", "555-2010", null },
                    { 101, "88 Ilinden Blvd", "Gluten", "O+", new DateOnly(1992, 11, 2), "elena.trajkovska@myhealth.local", "Elena", "Female", "Trajkovska", "PID-2011", "555-2011", null }
                });

            // Appointments for Nikola (DoctorId=100)
            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "AppointmentDate", "DoctorId", "PatientId", "Status" },
                values: new object[,]
                {
                    { 1000, new DateTime(2026, 2, 10, 9, 0, 0, 0, DateTimeKind.Utc), 100, 100, "Scheduled" },
                    { 1001, new DateTime(2026, 2, 12, 14, 30, 0, 0, DateTimeKind.Utc), 100, 101, "Scheduled" },
                    { 1002, new DateTime(2026, 1, 15, 11, 0, 0, 0, DateTimeKind.Utc), 100, 100, "Completed" },
                    { 1003, new DateTime(2026, 1, 20, 16, 15, 0, 0, DateTimeKind.Utc), 100, 101, "Completed" },
                    { 1004, new DateTime(2026, 1, 25, 10, 45, 0, 0, DateTimeKind.Utc), 100, 100, "Cancelled" }
                });

            // Diagnoses for finished appointments
            migrationBuilder.InsertData(
                table: "Diagnoses",
                columns: new[] { "Id", "AppointmentId", "CreatedAt", "Description" },
                values: new object[,]
                {
                    { 5000, 1002, new DateTime(2026, 1, 15, 11, 35, 0, 0, DateTimeKind.Utc), "Gastrointestinal evaluation.\nSymptoms: abdominal pain and bloating.\nPlan: blood tests, ultrasound, and diet adjustments." },
                    { 5001, 1002, new DateTime(2026, 1, 16, 9, 20, 0, 0, DateTimeKind.Utc), "Follow-up note: labs within normal range.\nRecommend probiotics and low FODMAP diet for 2 weeks." },
                    { 5002, 1003, new DateTime(2026, 1, 20, 16, 40, 0, 0, DateTimeKind.Utc), "Gluten sensitivity suspected.\nAdvised strict gluten-free diet and symptom tracking.\nPrescribed vitamin D supplementation." },
                    { 5003, 1004, new DateTime(2026, 1, 25, 8, 0, 0, 0, DateTimeKind.Utc), "Cancelled appointment.\nNo diagnosis recorded due to cancellation." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 5000);

            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 5001);

            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 5002);

            migrationBuilder.DeleteData(
                table: "Diagnoses",
                keyColumn: "Id",
                keyValue: 5003);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1000);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "Id",
                keyValue: 101);
        }
    }
}
