using System;
using System.ComponentModel.DataAnnotations;

namespace MyHealth.Models.ViewModels;

public sealed class AppointmentExaminationViewModel
{
	[Required]
	public int AppointmentId { get; set; }

	public string PatientFullName { get; set; } = string.Empty;
	public string? PatientEmail { get; set; }
	public string? PatientPhoneNumber { get; set; }
	public string? PatientBloodType { get; set; }
	public string? PatientAllergies { get; set; }
	public string? PatientAddress { get; set; }

	public DateTime AppointmentDate { get; set; }
	public string? AppointmentStatus { get; set; }

	[Required]
	[StringLength(2000)]
	public string Description { get; set; } = string.Empty;
}

