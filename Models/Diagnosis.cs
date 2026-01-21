using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models;

public sealed class Diagnosis
{
	public int Id { get; set; }

	public int AppointmentId { get; set; }
	public Appointment Appointment { get; set; } = null!;

	[Required]
	[StringLength(2000)]
	public string Description { get; set; } = string.Empty;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}