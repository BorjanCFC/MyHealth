using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models.ViewModels;

public sealed class DoctorCreateViewModel
{
	[Required]
	[StringLength(100)]
	public string FirstName { get; set; } = string.Empty;

	[Required]
	[StringLength(100)]
	public string LastName { get; set; } = string.Empty;

	[Required]
	[EmailAddress]
	[StringLength(256)]
	public string Email { get; set; } = string.Empty;

	[Required]
	[DataType(DataType.Password)]
	[StringLength(100, MinimumLength = 6)]
	public string Password { get; set; } = string.Empty;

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
}