using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentTeacherAppointment.Data;
using StudentTeacherAppointment.Models;
using StudentTeacherAppointment.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace StudentTeacherAppointment.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IAppointmentService _appointmentService;

        public StudentController(ApplicationDbContext db, IAppointmentService appointmentService)
        {
            _db = db;
            _appointmentService = appointmentService;
        }

        public async Task<IActionResult> BrowseTeachers()
        {
            var teachers = await _db.Teachers.Include(t => t.User).ToListAsync();
            return View(teachers);
        }

        public async Task<IActionResult> ViewTeacher(int id)
        {
            var teacher = await _db.Teachers.FindAsync(id);
            if (teacher == null) return NotFound();

            var availabilities = await _db.TeacherAvailabilities.Where(a => a.TeacherId == id).ToListAsync();
            ViewBag.Availabilities = availabilities;
            return View(teacher);
        }

        [HttpPost]
        public async Task<IActionResult> Book(int teacherId, DateTime date, TimeSpan time, string purpose)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            var appt = new Appointment
            {
                TeacherId = teacherId,
                StudentId = student.StudentId,
                AppointmentDate = date.Date,
                AppointmentTime = time,
                Purpose = purpose,
                Status = "Pending"
            };

            try
            {
                await _appointmentService.CreateAppointmentAsync(appt);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return BadRequest(ex.Message);
            }

            return RedirectToAction("MyAppointments");
        }

        public async Task<IActionResult> MyAppointments()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            var appts = await _db.Appointments.Where(a => a.StudentId == student.StudentId).ToListAsync();
            return View(appts);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var appt = await _db.Appointments.FindAsync(id);
            if (appt == null) return NotFound();
            appt.Status = "Canceled";
            await _db.SaveChangesAsync();
            return RedirectToAction("MyAppointments");
        }
    }
}