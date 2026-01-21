using System.Collections.Generic;
using MyHealth.Models;

namespace MyHealth.Models.ViewModels;

public sealed class AppointmentDetailsViewModel
{
	public Appointment Appointment { get; init; } = null!;
	public IReadOnlyList<Diagnosis> Diagnoses { get; init; } = new List<Diagnosis>();
}