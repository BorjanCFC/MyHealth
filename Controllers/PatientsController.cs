using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyHealth.Data;
using MyHealth.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MyHealth.Controllers
{
    [Authorize(Roles = "Admin,Patient,Doctor")]
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public PatientsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> MyPatients()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.DoctorId is null)
            {
                return Forbid();
            }

            var doctorId = user.DoctorId.Value;

            // All patients that have (or had) an appointment with this doctor
            var patients = await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .Select(a => a.Patient)
                .Distinct()
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();

            ViewData["IsDoctorView"] = true;
            return View("Index", patients);
        }

        // GET: Patients
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(string? fullName, string? allergies, string? bloodType, string? personalId)
        {
            IQueryable<Patient> query = _context.Patients;

            if (!string.IsNullOrWhiteSpace(fullName))
            {
                var term = fullName.Trim();
                query = query.Where(p =>
                    (p.FirstName + " " + p.LastName).Contains(term) ||
                    (p.LastName + " " + p.FirstName).Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(allergies))
            {
                var term = allergies.Trim();
                query = query.Where(p => p.Allergies != null && p.Allergies.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(bloodType))
            {
                var term = bloodType.Trim();
                query = query.Where(p => p.BloodType != null && p.BloodType.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(personalId))
            {
                var term = personalId.Trim();
                query = query.Where(p => p.PersonalIdNumber != null && p.PersonalIdNumber.Contains(term));
            }

            ViewData["FullNameFilter"] = fullName;
            ViewData["AllergiesFilter"] = allergies;
            ViewData["BloodTypeFilter"] = bloodType;
            ViewData["PersonalIdFilter"] = personalId;

            return View(await query
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync());
        }

        // GET: Patients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // GET: Patients/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Patients/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Email,PhoneNumber,Address,Allergies,BloodType,PersonalIdNumber,DateOfBirth,Gender")] Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patient);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // GET: Patients/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        // POST: Patients/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,PhoneNumber,Address,Allergies,BloodType,PersonalIdNumber,DateOfBirth,Gender,ProfileImagePath")] Patient patient)
        {
            if (id != patient.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            var existingPatient = await _context.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == patient.Id);
            if (existingPatient is null)
            {
                return NotFound();
            }

            try
            {
                _context.Update(patient);
                await _context.SaveChangesAsync();

                if (!string.Equals(existingPatient.Email, patient.Email, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(patient.Email))
                {
                    var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PatientId == patient.Id);
                    if (user is not null)
                    {
                        user.Email = patient.Email;
                        user.UserName = patient.Email;
                        user.NormalizedEmail = _userManager.NormalizeEmail(patient.Email);
                        user.NormalizedUserName = _userManager.NormalizeName(patient.Email);

                        await _userManager.UpdateAsync(user);
                    }
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PatientExists(patient.Id))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Patients/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .FirstOrDefaultAsync(m => m.Id == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // POST: Patients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient is null)
            {
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PatientId == id);
            if (user is not null)
            {
                await _userManager.DeleteAsync(user);
            }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.Id == id);
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.PatientId is null)
            {
                return Forbid();
            }

            return RedirectToAction(nameof(Details), new { id = user.PatientId.Value });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            try
            {
                if (file is null || file.Length == 0)
                {
                    TempData["ProfileUploadError"] = "Please select an image file.";
                    return RedirectToAction(nameof(MyProfile));
                }

                var extension = Path.GetExtension(file.FileName);
                string[] allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

                if (!allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                {
                    TempData["ProfileUploadError"] = "Only JPG, PNG, or WEBP images are allowed.";
                    return RedirectToAction(nameof(MyProfile));
                }

                const long maxBytes = 5 * 1024 * 1024;
                if (file.Length > maxBytes)
                {
                    TempData["ProfileUploadError"] = "File is too large (max 5MB).";
                    return RedirectToAction(nameof(MyProfile));
                }

                var user = await _userManager.GetUserAsync(User);
                if (user?.PatientId is null)
                {
                    return Forbid();
                }

                var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == user.PatientId.Value);
                if (patient is null)
                {
                    return NotFound();
                }

                var webRoot = _environment.WebRootPath;
                if (string.IsNullOrWhiteSpace(webRoot))
                {
                    webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
                }

                var uploadsRoot = Path.Combine(webRoot, "uploads", "patients");
                Directory.CreateDirectory(uploadsRoot);

                var fileName = $"patient_{patient.Id}_{Guid.NewGuid():N}{extension}";
                var physicalPath = Path.Combine(uploadsRoot, fileName);

                await using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                patient.ProfileImagePath = $"/uploads/patients/{fileName}";
                _context.Update(patient);
                await _context.SaveChangesAsync();

                TempData["ProfileUploadSuccess"] = "Profile picture updated.";
                return RedirectToAction(nameof(MyProfile));
            }
            catch (Exception ex)
            {
                TempData["ProfileUploadError"] = $"Upload failed: {ex.Message}";
                return RedirectToAction(nameof(MyProfile));
            }
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> EditMyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.PatientId is null)
            {
                return Forbid();
            }

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == user.PatientId.Value);
            if (patient is null)
            {
                return NotFound();
            }

            return View("EditMyProfile", patient);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> EditMyProfile([Bind("Id,PhoneNumber,Address,Allergies,BloodType,PersonalIdNumber,DateOfBirth,Gender")] Patient posted)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.PatientId is null)
            {
                return Forbid();
            }

            if (posted.Id != user.PatientId.Value)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                var patientForRedisplay = await _context.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == user.PatientId.Value);
                if (patientForRedisplay is null)
                {
                    return NotFound();
                }

                return View("EditMyProfile", patientForRedisplay);
            }

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == user.PatientId.Value);
            if (patient is null)
            {
                return NotFound();
            }

            // Allowed fields only (email/first/last are intentionally not updated)
            patient.PhoneNumber = posted.PhoneNumber;
            patient.Address = posted.Address;
            patient.Allergies = posted.Allergies;
            patient.BloodType = posted.BloodType;
            patient.PersonalIdNumber = posted.PersonalIdNumber;
            patient.DateOfBirth = posted.DateOfBirth;
            patient.Gender = posted.Gender;

            _context.Update(patient);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyProfile));
        }
    }
}
