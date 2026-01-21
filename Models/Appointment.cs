using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models;

public sealed class Appointment
{
	public int Id { get; set; }

	public int DoctorId { get; set; }
	public Doctor Doctor { get; set; } = null!;

	public int PatientId { get; set; }
	public Patient Patient { get; set; } = null!;

	public DateTime AppointmentDate { get; set; }

	public string? Status { get; set; }

	public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
}