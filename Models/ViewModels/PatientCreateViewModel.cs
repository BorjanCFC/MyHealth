using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models.ViewModels;

public sealed class PatientCreateViewModel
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

	[StringLength(300)]
	public string? Address { get; set; }

	[StringLength(500)]
	public string? Allergies { get; set; }

	public string? BloodType { get; set; }

	[StringLength(50)]
	public string? PersonalIdNumber { get; set; }

	public DateOnly? DateOfBirth { get; set; }

	public string? Gender { get; set; }
}