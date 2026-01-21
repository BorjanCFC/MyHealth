using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyHealth.Data;
using MyHealth.Models;
using MyHealth.Models.ViewModels;

namespace MyHealth.Controllers
{
	[Authorize(Roles = "Admin,Doctor,Patient")]
	public class AppointmentsController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public AppointmentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		[Authorize(Roles = "Doctor")]
		public async Task<IActionResult> MyAppointments()
		{
			var user = await _userManager.GetUserAsync(User);
			if (user is null)
			{
				return Forbid();
			}

			if (user.DoctorId is null)
			{
				var email = user.Email ?? user.UserName;
				if (string.IsNullOrWhiteSpace(email))
				{
					return Forbid();
				}

				var doctorByEmail = await _context.Doctors.FirstOrDefaultAsync(d => d.Email == email);
				if (doctorByEmail is null)
				{
					return Forbid();
				}

				user.DoctorId = doctorByEmail.Id;
				await _userManager.UpdateAsync(user);
			}

			var doctorId = user.DoctorId.Value;

			var appointments = await _context.Appointments
				.Include(a => a.Patient)
				.Include(a => a.Doctor)
				.Where(a => a.DoctorId == doctorId)
				.OrderBy(a => a.AppointmentDate)
				.ToListAsync();

			return View("MyAppointmentsDoctor", appointments);
		}

		[Authorize(Roles = "Patient")]
		public async Task<IActionResult> MyAppointmentsPatient()
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.PatientId is null)
			{
				return Forbid();
			}

			var patientId = user.PatientId.Value;

			var appointments = await _context.Appointments
				.Include(a => a.Patient)
				.Include(a => a.Doctor)
				.Where(a => a.PatientId == patientId)
				.OrderBy(a => a.AppointmentDate)
				.ToListAsync();

			return View("MyAppointmentsPatient", appointments);
		}

		[Authorize(Roles = "Doctor")]
		public async Task<IActionResult> MyDetails(int id)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.DoctorId is null)
			{
				return Forbid();
			}

			var appointment = await _context.Appointments
				.Include(a => a.Patient)
				.Include(a => a.Doctor)
				.Include(a => a.Diagnoses)
				.FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == user.DoctorId.Value);

			if (appointment is null)
			{
				return NotFound();
			}

			var model = new AppointmentDetailsViewModel
			{
				Appointment = appointment,
				Diagnoses = appointment.Diagnoses
					.OrderByDescending(d => d.CreatedAt)
					.ToList(),
			};

			return View("MyDetailsDoctor", model);
		}

		[Authorize(Roles = "Patient")]
		public async Task<IActionResult> MyDetailsPatient(int id)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.PatientId is null)
			{
				return Forbid();
			}

			var appointment = await _context.Appointments
				.Include(a => a.Patient)
				.Include(a => a.Doctor)
				.Include(a => a.Diagnoses)
				.FirstOrDefaultAsync(a => a.Id == id && a.PatientId == user.PatientId.Value);

			if (appointment is null)
			{
				return NotFound();
			}

			var model = new AppointmentDetailsViewModel
			{
				Appointment = appointment,
				Diagnoses = appointment.Diagnoses
					.OrderByDescending(d => d.CreatedAt)
					.ToList(),
			};

			return View("MyDetailsPatient", model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Patient")]
		public async Task<IActionResult> CancelByPatient(int id)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.PatientId is null)
			{
				return Forbid();
			}

			var appointment = await _context.Appointments
				.Include(a => a.Diagnoses)
				.FirstOrDefaultAsync(a => a.Id == id && a.PatientId == user.PatientId.Value);

			if (appointment is null)
			{
				return NotFound();
			}

			if (!string.Equals(appointment.Status, "Scheduled", StringComparison.OrdinalIgnoreCase))
			{
				return RedirectToAction(nameof(MyAppointmentsPatient));
			}

			appointment.Status = "Cancelled";
			appointment.Diagnoses.Add(new Diagnosis
			{
				AppointmentId = appointment.Id,
				Description = "Cancelled by the patient.",
				CreatedAt = DateTime.UtcNow,
			});

			_context.Update(appointment);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(MyAppointmentsPatient));
		}

		[Authorize(Roles = "Admin")]

        public async Task<IActionResult> Index()
		{
			var appointments = await _context.Appointments
				.Include(a => a.Patient)
				.Include(a => a.Doctor)
				.OrderBy(a => a.AppointmentDate)
				.ToListAsync();
			return View(appointments);
        }

        // Doctor creates appointment (for his patients only, but can select any doctor in selected department)
        [Authorize(Roles = "Doctor")]
		public async Task<IActionResult> Create()
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.DoctorId is null)
			{
				return Forbid();
			}

			var doctorId = user.DoctorId.Value;

			var patients = await _context.Appointments
				.Where(a => a.DoctorId == doctorId)
				.Select(a => a.Patient)
				.Distinct()
				.OrderBy(p => p.LastName)
				.ThenBy(p => p.FirstName)
				.ToListAsync();

			var departments = await _context.Doctors
				.Where(d => d.DepartmentInfo != null && d.DepartmentInfo != "")
				.Select(d => d.DepartmentInfo!)
				.Distinct()
				.OrderBy(d => d)
				.ToListAsync();

			ViewData["PatientId"] = new SelectList(
	patients.Select(p => new
	{
		p.Id,
		FullName = $"{p.FirstName} {p.LastName}",
	}),
	"Id",
	"FullName"
);

			ViewData["Departments"] = new SelectList(departments);

			// initially empty until department selected
			ViewData["DoctorId"] = new SelectList(Enumerable.Empty<SelectListItem>());

			return View("CreateDoctor", new AppointmentCreateViewModel
			{
				AppointmentDate = DateTime.Now.AddDays(1),
			});
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Doctor,Patient")]
		public async Task<IActionResult> DoctorsByDepartment(string department)
		{
			if (string.IsNullOrWhiteSpace(department))
			{
				return Json(Array.Empty<object>());
			}

			var doctors = await _context.Doctors
				.Where(d => d.DepartmentInfo == department)
				.OrderBy(d => d.LastName)
				.ThenBy(d => d.FirstName)
				.Select(d => new
				{
					id = d.Id,
					fullName = $"Dr. {d.FirstName} {d.LastName}",
				})
				.ToListAsync();

			return Json(doctors);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Doctor")]
		public async Task<IActionResult> Create(AppointmentCreateViewModel model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.DoctorId is null)
			{
				return Forbid();
			}

			var currentDoctorId = user.DoctorId.Value;

			// Validate patient is in "My Patients"
			var allowedPatientIds = await _context.Appointments
				.Where(a => a.DoctorId == currentDoctorId)
				.Select(a => a.PatientId)
				.Distinct()
				.ToListAsync();

			if (!allowedPatientIds.Contains(model.PatientId))
			{
				ModelState.AddModelError(nameof(model.PatientId), "You can only create appointments for your patients.");
			}

			// Validate chosen doctor is in department
			var selectedDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == model.DoctorId);
			if (selectedDoctor is null || selectedDoctor.DepartmentInfo != model.Department)
			{
				ModelState.AddModelError(nameof(model.DoctorId), "Selected doctor is not in the selected department.");
			}

			if (!ModelState.IsValid)
			{
				// Rebuild dropdowns
				var patients = await _context.Appointments
					.Where(a => a.DoctorId == currentDoctorId)
					.Select(a => a.Patient)
					.Distinct()
					.OrderBy(p => p.LastName)
					.ThenBy(p => p.FirstName)
					.ToListAsync();

				var departments = await _context.Doctors
					.Where(d => d.DepartmentInfo != null && d.DepartmentInfo != "")
					.Select(d => d.DepartmentInfo!)
					.Distinct()
					.OrderBy(d => d)
					.ToListAsync();

				ViewData["PatientId"] = new SelectList(patients, "Id", "FirstName", model.PatientId);
				ViewData["Departments"] = new SelectList(departments, model.Department);

				// If department selected, prefill doctors list
				var doctorsForDept = await _context.Doctors
					.Where(d => d.DepartmentInfo == model.Department)
					.OrderBy(d => d.LastName)
					.ThenBy(d => d.FirstName)
					.Select(d => new { d.Id, Name = $"Dr. {d.FirstName} {d.LastName}" })
					.ToListAsync();

				ViewData["DoctorId"] = new SelectList(doctorsForDept, "Id", "Name", model.DoctorId);

				return View("CreateDoctor", model);
			}

			var appointment = new Appointment
			{
				PatientId = model.PatientId,
				DoctorId = model.DoctorId,
				AppointmentDate = model.AppointmentDate,
				Status = "Scheduled",
			};

			_context.Appointments.Add(appointment);
			await _context.SaveChangesAsync();

			// Redirect to the currently logged in doctor's MyAppointments page
			return RedirectToAction(nameof(MyAppointments));
		}

		[Authorize(Roles = "Patient")]
		public async Task<IActionResult> CreatePatient()
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.PatientId is null)
			{
				return Forbid();
			}

			var departments = await _context.Doctors
				.Where(d => d.DepartmentInfo != null && d.DepartmentInfo != "")
				.Select(d => d.DepartmentInfo!)
				.Distinct()
				.OrderBy(d => d)
				.ToListAsync();

			ViewData["Departments"] = new SelectList(departments);

			// initially empty until department selected
			ViewData["DoctorId"] = new SelectList(Enumerable.Empty<SelectListItem>());

			return View("CreatePatient", new AppointmentCreateViewModel
			{
				PatientId = user.PatientId.Value,
				AppointmentDate = DateTime.Now.AddDays(1),
			});
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Patient")]
		public async Task<IActionResult> CreatePatient(AppointmentCreateViewModel model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.PatientId is null)
			{
				return Forbid();
			}

			// Force patient id to logged-in patient (prevents tampering)
			model.PatientId = user.PatientId.Value;

			// Validate chosen doctor is in department
			var selectedDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == model.DoctorId);
			if (selectedDoctor is null || selectedDoctor.DepartmentInfo != model.Department)
			{
				ModelState.AddModelError(nameof(model.DoctorId), "Selected doctor is not in the selected department.");
			}

			if (!ModelState.IsValid)
			{
				var departments = await _context.Doctors
					.Where(d => d.DepartmentInfo != null && d.DepartmentInfo != "")
					.Select(d => d.DepartmentInfo!)
					.Distinct()
					.OrderBy(d => d)
					.ToListAsync();

				ViewData["Departments"] = new SelectList(departments, model.Department);

				var doctorsForDept = await _context.Doctors
					.Where(d => d.DepartmentInfo == model.Department)
					.OrderBy(d => d.LastName)
					.ThenBy(d => d.FirstName)
					.Select(d => new { d.Id, Name = $"Dr. {d.FirstName} {d.LastName}" })
					.ToListAsync();

				ViewData["DoctorId"] = new SelectList(doctorsForDept, "Id", "Name", model.DoctorId);

				return View("CreatePatient", model);
			}

			var appointment = new Appointment
			{
				PatientId = model.PatientId,
				DoctorId = model.DoctorId,
				AppointmentDate = model.AppointmentDate,
				Status = "Scheduled",
			};

			_context.Appointments.Add(appointment);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(MyAppointmentsPatient));
		}

		[Authorize(Roles = "Doctor")]
		public async Task<IActionResult> Examine(int id)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.DoctorId is null)
			{
				return Forbid();
			}

			var appointment = await _context.Appointments
				.Include(a => a.Patient)
				.FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == user.DoctorId.Value);

			if (appointment is null)
			{
				return NotFound();
			}

			if (!string.Equals(appointment.Status, "Scheduled", StringComparison.OrdinalIgnoreCase))
			{
				return RedirectToAction(nameof(MyAppointments));
			}

			var vm = new AppointmentExaminationViewModel
			{
				AppointmentId = appointment.Id,
				PatientFullName = $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
				PatientEmail = appointment.Patient.Email,
				PatientPhoneNumber = appointment.Patient.PhoneNumber,
				PatientBloodType = appointment.Patient.BloodType,
				PatientAllergies = appointment.Patient.Allergies,
				PatientAddress = appointment.Patient.Address,
				AppointmentDate = appointment.AppointmentDate,
				AppointmentStatus = appointment.Status,
			};

			return View("Examine", vm);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Doctor")]
		public async Task<IActionResult> Examine(AppointmentExaminationViewModel model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (user?.DoctorId is null)
			{
				return Forbid();
			}

			if (!ModelState.IsValid)
			{
				return View("Examine", model);
			}

			var appointment = await _context.Appointments
				.AsTracking()
				.FirstOrDefaultAsync(a => a.Id == model.AppointmentId && a.DoctorId == user.DoctorId.Value);

			if (appointment is null)
			{
				return NotFound();
			}

			if (!string.Equals(appointment.Status, "Scheduled", StringComparison.OrdinalIgnoreCase))
			{
				return RedirectToAction(nameof(MyAppointments));
			}

			// 1) Complete appointment (this is what moves it to Finished for BOTH doctor and patient)
			appointment.Status = "Completed";
			_context.Entry(appointment).Property(a => a.Status).IsModified = true;

			// 2) Add diagnosis record
			_context.Diagnoses.Add(new Diagnosis
			{
				AppointmentId = appointment.Id,
				Description = model.Description,
				CreatedAt = DateTime.UtcNow,
			});

			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(MyAppointments));
		}

		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> CreateAdmin()
		{
			var departments = await _context.Doctors
				.Where(d => d.DepartmentInfo != null && d.DepartmentInfo != "")
				.Select(d => d.DepartmentInfo!)
				.Distinct()
				.OrderBy(d => d)
				.ToListAsync();

			var patients = await _context.Patients
				.OrderBy(p => p.LastName)
				.ThenBy(p => p.FirstName)
				.Select(p => new
				{
					p.Id,
					FullName = $"{p.FirstName} {p.LastName}",
				})
				.ToListAsync();

			ViewData["Departments"] = new SelectList(departments);

			// empty until department is selected (same as Doctor create)
			ViewData["DoctorId"] = new SelectList(Enumerable.Empty<SelectListItem>());
			ViewData["PatientId"] = new SelectList(patients, "Id", "FullName");

			return View("CreateAdmin", new AppointmentCreateViewModel
			{
				AppointmentDate = DateTime.Now.AddDays(1),
			});
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> CreateAdmin(AppointmentCreateViewModel model)
		{
			// Validate chosen doctor is in department (same idea as Doctor/Patient flows)
			var selectedDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == model.DoctorId);
			if (selectedDoctor is null || selectedDoctor.DepartmentInfo != model.Department)
			{
				ModelState.AddModelError(nameof(model.DoctorId), "Selected doctor is not in the selected department.");
			}

			if (!ModelState.IsValid)
			{
				var departments = await _context.Doctors
					.Where(d => d.DepartmentInfo != null && d.DepartmentInfo != "")
					.Select(d => d.DepartmentInfo!)
					.Distinct()
					.OrderBy(d => d)
					.ToListAsync();

				var patients = await _context.Patients
					.OrderBy(p => p.LastName)
					.ThenBy(p => p.FirstName)
					.Select(p => new
					{
						p.Id,
						FullName = $"{p.FirstName} {p.LastName}",
					})
					.ToListAsync();

				ViewData["Departments"] = new SelectList(departments, model.Department);
				ViewData["PatientId"] = new SelectList(patients, "Id", "FullName", model.PatientId);

				// If department selected -> prefill doctors, else keep empty
				if (!string.IsNullOrWhiteSpace(model.Department))
				{
					var doctorsForDept = await _context.Doctors
						.Where(d => d.DepartmentInfo == model.Department)
						.OrderBy(d => d.LastName)
						.ThenBy(d => d.FirstName)
						.Select(d => new { d.Id, Name = $"Dr. {d.FirstName} {d.LastName}" })
						.ToListAsync();

					ViewData["DoctorId"] = new SelectList(doctorsForDept, "Id", "Name", model.DoctorId);
				}
				else
				{
					ViewData["DoctorId"] = new SelectList(Enumerable.Empty<SelectListItem>());
				}

				return View("CreateAdmin", model);
			}

			var appointment = new Appointment
			{
				DoctorId = model.DoctorId,
				PatientId = model.PatientId,
				AppointmentDate = model.AppointmentDate,
				Status = "Scheduled",
			};

			_context.Appointments.Add(appointment);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}
	}
}
