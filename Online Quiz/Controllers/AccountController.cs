using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Online_Quiz.Data;
using Online_Quiz.Models;
using Online_Quiz.Models.ViewModels;

namespace Online_Quiz.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AccountController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterStudentViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (await _db.Students.AnyAsync(s => s.Email == vm.Email))
            {
                ModelState.AddModelError(nameof(vm.Email), "Email already registered");
                return View(vm);
            }

            var student = new Student { Name = vm.Name, Email = vm.Email };
            student.PasswordHash = new PasswordHasher<Student>().HashPassword(student, vm.Password);
            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            // sign in
            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, student.Name),
                new Claim("UserId", student.Id.ToString()),
                new Claim(ClaimTypes.Role, "Student")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return RedirectToAction("Dashboard", "Student");
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(vm);

            if (vm.Role == "Teacher")
            {
                var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.Email == vm.Email);
                if (teacher == null)
                {
                    ModelState.AddModelError("", "Invalid credentials");
                    return View(vm);
                }

                var hasher = new PasswordHasher<Teacher>();
                var res = hasher.VerifyHashedPassword(teacher, teacher.PasswordHash, vm.Password);
                if (res == PasswordVerificationResult.Success)
                {
                    var claims = new List<Claim> {
                        new Claim(ClaimTypes.Name, teacher.Name),
                        new Claim("UserId", teacher.Id.ToString()),
                        new Claim(ClaimTypes.Role, "Teacher")
                    };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                    return RedirectToLocal(returnUrl ?? Url.Action("Dashboard", "Teacher"));
                }
            }
            else // Student
            {
                var student = await _db.Students.FirstOrDefaultAsync(s => s.Email == vm.Email);
                if (student == null)
                {
                    ModelState.AddModelError("", "Invalid credentials");
                    return View(vm);
                }

                var hasher = new PasswordHasher<Student>();
                var res = hasher.VerifyHashedPassword(student, student.PasswordHash, vm.Password);
                if (res == PasswordVerificationResult.Success)
                {
                    var claims = new List<Claim> {
                        new Claim(ClaimTypes.Name, student.Name),
                        new Claim("UserId", student.Id.ToString()),
                        new Claim(ClaimTypes.Role, "Student")
                    };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                    return RedirectToLocal(returnUrl ?? Url.Action("Dashboard", "Student"));
                }
            }

            ModelState.AddModelError("", "Invalid credentials");
            return View(vm);
        }

        private IActionResult RedirectToLocal(string url)
        {
            if (Url.IsLocalUrl(url)) return Redirect(url);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}

