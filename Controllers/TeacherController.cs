using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentTeacherAppointment.Data;
using StudentTeacherAppointment.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace StudentTeacherAppointment.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TeacherController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return NotFound();

            var appointments = await _db.Appointments.Where(a => a.TeacherId == teacher.TeacherId && a.Status != "Canceled").ToListAsync();
            return View(appointments);
        }

        public IActionResult SetAvailability() => View();

        [HttpPost]
        public async Task<IActionResult> SetAvailability(TeacherAvailability vm)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return NotFound();

            vm.TeacherId = teacher.TeacherId;
            _db.TeacherAvailabilities.Add(vm);
            await _db.SaveChangesAsync();

            return RedirectToAction("Dashboard");
        }
    }
}