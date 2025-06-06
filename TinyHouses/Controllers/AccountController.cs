using Microsoft.AspNetCore.Mvc;
using TinyHouses.Models;
using TinyHouses.Services;
using TinyHouses.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace TinyHouses.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserService _userService;

        public AccountController(UserService userService)
        {
            _userService = userService;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var user = await _userService.GetUserByEmailAsync(email);
                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    if (!user.IsActive)
                    {
                        ViewBag.Error = "Hesabınız pasif durumda. Lütfen yönetici ile iletişime geçin.";
                        return View();
                    }

                    var claims = new List<Claim>
                    {
                        new Claim("UserID", user.UserID.ToString()),
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, user.Role),
                        new Claim(ClaimTypes.Email, user.Email)
                    };
                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true, // Cookie kalıcı olsun mu?
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30) // Süre
                    };
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity), authProperties);

                    if (user.Role == "Admin")
                        return RedirectToAction("Dashboard", "Admin");
                    if (user.Role == "Host")
                        return RedirectToAction("Index", "Host");
                    
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = "E-posta veya şifre yanlış.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Giriş yapılırken bir hata oluştu.";
                return View();
            }
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserDto model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _userService.RegisterUserAsync(model);
                    TempData["Message"] = "Kayıt başarılı, şimdi giriş yapabilirsiniz.";
                    return RedirectToAction("Login");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
