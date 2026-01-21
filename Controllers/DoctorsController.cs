using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyHealth.Data;
using MyHealth.Models;
using MyHealth.Models.ViewModels;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MyHealth.Controllers
{
    [Authorize(Roles = "Admin,Doctor")]
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;

        public DoctorsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
        }

        // GET: Doctors
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(string? name, string? specialization, string? department)
        {
            IQueryable<Doctor> query = _context.Doctors;

            if (!string.IsNullOrWhiteSpace(name))
            {
                var term = name.Trim();
                query = query.Where(d =>
                    d.FirstName.Contains(term) ||
                    d.LastName.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(specialization))
            {
                var term = specialization.Trim();
                query = query.Where(d => d.Specialization != null && d.Specialization.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(department))
            {
                var term = department.Trim();
                query = query.Where(d => d.DepartmentInfo != null && d.DepartmentInfo.Contains(term));
            }

            ViewData["NameFilter"] = name;
            ViewData["SpecializationFilter"] = specialization;
            ViewData["DepartmentFilter"] = department;

            return View(await query
                .OrderBy(d => d.LastName)
                .ThenBy(d => d.FirstName)
                .ToListAsync());
        }

        // GET: Doctors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // GET: Doctors/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Doctors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(DoctorCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Email is required.");
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser is not null)
            {
                ModelState.AddModelError(nameof(model.Email), "A user with this email already exists.");
                return View(model);
            }

            var doctor = new Doctor
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Specialization = model.Specialization,
                YearsOfExperience = model.YearsOfExperience,
                DepartmentInfo = model.DepartmentInfo,
                LicenseNumber = model.LicenseNumber,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                DoctorId = doctor.Id,
            };

            var createUserResult = await _userManager.CreateAsync(user, model.Password);
            if (!createUserResult.Succeeded)
            {
                _context.Doctors.Remove(doctor);
                await _context.SaveChangesAsync();

                foreach (var error in createUserResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Doctor");

            return RedirectToAction(nameof(Index));
        }

        // GET: Doctors/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        // POST: Doctors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,PhoneNumber,Specialization,YearsOfExperience,DepartmentInfo,LicenseNumber,DateOfBirth,Gender,ProfileImagePath")] Doctor doctor)
        {
            if (id != doctor.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(doctor);
            }

            var existingDoctor = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == doctor.Id);
            if (existingDoctor is null)
            {
                return NotFound();
            }

            try
            {
                _context.Update(doctor);
                await _context.SaveChangesAsync();

                // Sync Identity user email/username if email changed
                if (!string.Equals(existingDoctor.Email, doctor.Email, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(doctor.Email))
                {
                    var user = await _userManager.Users.FirstOrDefaultAsync(u => u.DoctorId == doctor.Id);
                    if (user is not null)
                    {
                        user.Email = doctor.Email;
                        user.UserName = doctor.Email;
                        user.NormalizedEmail = _userManager.NormalizeEmail(doctor.Email);
                        user.NormalizedUserName = _userManager.NormalizeName(doctor.Email);

                        await _userManager.UpdateAsync(user);
                    }
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DoctorExists(doctor.Id))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Doctors/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // POST: Doctors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor is null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Delete linked identity user (if any)
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.DoctorId == id);
            if (user is not null)
            {
                await _userManager.DeleteAsync(user);
            }

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool DoctorExists(int id)
        {
            return _context.Doctors.Any(e => e.Id == id);
        }

        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.DoctorId is null)
            {
                return Forbid();
            }

            return RedirectToAction(nameof(Details), new { id = user.DoctorId.Value });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Doctor")]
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
                if (user?.DoctorId is null)
                {
                    return Forbid();
                }

                var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == user.DoctorId.Value);
                if (doctor is null)
                {
                    return NotFound();
                }

                // Some setups can have WebRootPath null. Fallback to ContentRootPath/wwwroot.
                var webRoot = _environment.WebRootPath;
                if (string.IsNullOrWhiteSpace(webRoot))
                {
                    webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
                }

                var uploadsRoot = Path.Combine(webRoot, "uploads", "doctors");
                Directory.CreateDirectory(uploadsRoot);

                var fileName = $"doctor_{doctor.Id}_{Guid.NewGuid():N}{extension}";
                var physicalPath = Path.Combine(uploadsRoot, fileName);

                await using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                doctor.ProfileImagePath = $"/uploads/doctors/{fileName}";
                _context.Update(doctor);
                await _context.SaveChangesAsync();

                TempData["ProfileUploadSuccess"] = "Profile picture updated.";
                return RedirectToAction(nameof(MyProfile));
            }
            catch (Exception ex)
            {
                // Prevent app crash and show message instead.
                TempData["ProfileUploadError"] = $"Upload failed: {ex.Message}";
                return RedirectToAction(nameof(MyProfile));
            }
        }
    }
}
