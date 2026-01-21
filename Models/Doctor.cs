using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models;

public sealed class Doctor
{
	public int Id { get; set; }

	[Required]
	[StringLength(100)]
	public string FirstName { get; set; } = string.Empty;

	[Required]
	[StringLength(100)]
	public string LastName { get; set; } = string.Empty;

	[EmailAddress]
	[StringLength(256)]
	public string? Email { get; set; }

	[Phone]
	[StringLength(30)]
	public string? PhoneNumber { get; set; }

	[StringLength(150)]
	public string? Specialization { get; set; }

	[Range(0, 40)]
	public int YearsOfExperience { get; set; }

	[StringLength(200)]
	public string? DepartmentInfo { get; set; }

	[StringLength(100)]
	public string? LicenseNumber { get; set; }

	public DateOnly? DateOfBirth { get; set; }

	public string? Gender { get; set; }

	[StringLength(500)]
	public string? ProfileImagePath { get; set; }

	public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}