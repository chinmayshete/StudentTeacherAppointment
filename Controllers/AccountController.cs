using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using StudentTeacherAppointment.Data;
using StudentTeacherAppointment.Models;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace StudentTeacherAppointment.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            //if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            //    return Redirect(returnUrl);

            //return RedirectToAction("Index", "Home");

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (user.Role == "Teacher")
            {
                return RedirectToAction("Dashboard", "Teacher");
            }
            else if (user.Role == "Student")
            {
                return RedirectToAction("BrowseTeachers", "Student");
            }

            // fallback
            return RedirectToAction("Index", "Home");
        }

        //[HttpGet]
        //public IActionResult Register() => View();

        //[HttpPost]
        //public async Task<IActionResult> Register(string email, string password, string role = "Student")
        //{
        //    if (await _db.Users.AnyAsync(u => u.Email == email))
        //    {
        //        ModelState.AddModelError("", "Email already registered");
        //        return View();
        //    }

        //    var user = new User
        //    {
        //        Email = email,
        //        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
        //        Role = role
        //    };

        //    _db.Users.Add(user);
        //    await _db.SaveChangesAsync();

        //    // If role==Teacher or Student create records (optional approval step can be added)
        //    if (role == "Teacher")
        //    {
        //        _db.Teachers.Add(new Teacher { UserId = user.UserId, FirstName = "", LastName = "" });
        //    }
        //    else if (role == "Student")
        //    {
        //        _db.Students.Add(new Student { UserId = user.UserId, FirstName = "", LastName = "" });
        //    }

        //    await _db.SaveChangesAsync();

        //    return RedirectToAction("Login");
        //}

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password, string role = "Student")
        {
            // ✅ Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Email and Password are required.");
                return View();
            }

            // ✅ Check if email already exists
            if (await _db.Users.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError("", "Email already registered.");
                return View();
            }

            // ✅ Create new user
            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role   // 🔥 Important: save the selected role
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // ✅ Create role-specific record
            if (role.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                _db.Teachers.Add(new Teacher
                {
                    UserId = user.UserId,
                    FirstName = "",
                    LastName = ""
                });
            }
            else if (role.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                _db.Students.Add(new Student
                {
                    UserId = user.UserId,
                    FirstName = "",
                    LastName = ""
                });
            }

            await _db.SaveChangesAsync();

            // ✅ Optionally auto-login after registration (optional)
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // ✅ Redirect based on role
            if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "Admin");
            else if (user.Role.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Dashboard", "Teacher");
            else if (user.Role.Equals("Student", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("BrowseTeachers", "Student");

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();
    }
}