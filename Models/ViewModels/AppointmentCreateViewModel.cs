using System;
using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models.ViewModels;

public sealed class AppointmentCreateViewModel
{
	[Required]
	public int PatientId { get; set; }

	[StringLength(200)]
	public string? Department { get; set; }

	[Required]
	public int DoctorId { get; set; }

	[Required]
	public DateTime AppointmentDate { get; set; }
}