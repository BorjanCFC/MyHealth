using Microsoft.AspNetCore.Identity;

namespace MyHealth.Models;

public sealed class ApplicationUser : IdentityUser
{
	public int? DoctorId { get; set; }
	public Doctor? Doctor { get; set; }

	public int? PatientId { get; set; }
	public Patient? Patient { get; set; }
}