using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MyVinCafeNewMvc.Data;
using MyVinCafeNewMvc.Models;
using System.Security.Claims;

namespace MyVinCafeNewMvc.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Customer");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Users model)
        {
            if (ModelState.IsValid)
            {
                
                bool isUsernameTaken = _context.Users.Any(u => u.Username == model.Username);
                if (isUsernameTaken)
                {
                    ViewBag.ErrorMessage = "Username tersebut sudah digunakan! Silakan pilih username lain.";
                    return View(model);
                }

                
                model.Role = "Member";
                model.UserIsEmployee = false;

                _context.Users.Add(model);
                await _context.SaveChangesAsync();

               
                TempData["SuccessMessage"] = "Akun berhasil dibuat! Silakan login.";
                return RedirectToAction("Login");
            }

            return View(model);
        }

        
        public IActionResult Login()
        {
            // Jika sudah login, lempar ke Beranda
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Customer");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("NamaLengkap", string.IsNullOrEmpty(user.NamaLengkap) ? user.Username : user.NamaLengkap),
                    new Claim("Email", user.Email ?? ""),
                    new Claim("IsEmployee", user.UserIsEmployee.ToString())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                // --- PERUBAHAN ADA DI SINI: REDIRECT BERDASARKAN ROLE MENGGUNAKAN SWITCH CASE ---
                switch (user.Role)
                {
                    case "Admin":
                        return RedirectToAction("Dashboard", "Admin");
                    case "Owner":
                        // Arahkan Owner ke halaman yang paling relevan baginya, misal Bahan atau Dashboard
                        return RedirectToAction("Index", "Bahan");
                    case "Supervisor":
                        // Arahkan Supervisor ke halaman Menu
                        return RedirectToAction("Index", "Menu");
                    case "Kasir":
                        // Arahkan Kasir ke sistem POS Kasir
                        return RedirectToAction("Index", "Kasir");
                    default:
                        // Jika role adalah Member atau tidak terdaftar, arahkan ke Beranda Pelanggan
                        return RedirectToAction("Index", "Customer");
                }
            }

            ViewBag.ErrorMessage = "Username atau Password salah! Silakan coba lagi.";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Arahkan ke beranda pelanggan saat keluar
            return RedirectToAction("Index", "Customer");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}