using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models;

public sealed class Patient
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

	[StringLength(300)]
	public string? Address { get; set; }

	[StringLength(500)]
	public string? Allergies { get; set; }

	public string? BloodType { get; set; }

	[StringLength(50)]
	public string? PersonalIdNumber { get; set; }

	public DateOnly? DateOfBirth { get; set; }

	public string? Gender { get; set; }

    [StringLength(500)]
    public string? ProfileImagePath { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}