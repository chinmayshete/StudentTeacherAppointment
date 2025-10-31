using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentTeacherAppointment.Data;
using Microsoft.EntityFrameworkCore;

namespace StudentTeacherAppointment.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var users = await _db.Users.ToListAsync();
            var totalAppts = await _db.Appointments.CountAsync();
            ViewBag.TotalAppointments = totalAppts;
            return View(users);
        }
    }
}