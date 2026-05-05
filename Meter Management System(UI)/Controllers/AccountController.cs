using Meter_Management_System_UI_.Interfaces;
using Meter_Management_System_UI_.Models.ViewModel;
using Meter_Management_System_UI_.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Meter_Management_System_UI_.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var authResult = await _authService.LoginAsync(model);

            if (authResult == null || !authResult.IsAuthenticated)
            {
                ModelState.AddModelError("", authResult?.Message ?? "Invalid login attempt.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(authResult.Token))
            {
                TokenStorage.Save(HttpContext, authResult.Token);
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, model.Email),
            new Claim("JWToken", authResult.Token)
        };

                if (authResult.Roles != null)
                {
                    foreach (var role in authResult.Roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Meter");
            }

            ModelState.AddModelError("", "Token not found.");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.RegisterAsync(model);

            if (result.IsAuthenticated)
            {
                TempData["SuccessMessage"] = "Account created successfully! Please login.";
                return RedirectToAction("Login");
            }
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }
    }
}
