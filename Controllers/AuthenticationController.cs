using CipherVault.Interfaces;
using CipherVault.Interfaces.Repositories;
using CipherVault.Interfaces.Services;
using CipherVault.ViewModels;
//using Microsoft.AspNetCore.Authentication;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CipherVault.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly CipherVault.Interfaces.Services.IAuthenticationService _authenticationService;
        private readonly IUserRepository _userRepository;

        public AuthenticationController(CipherVault.Interfaces.Services.IAuthenticationService authenticationService,IUserRepository userRepository)
        {
            _authenticationService = authenticationService;
            _userRepository= userRepository;
        }

        // GET: Authentication/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Authentication/Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool result = await _authenticationService.RegisterAsync(model);

            if (!result)
            {
                ModelState.AddModelError("", "Email already exists.");
                return View(model);
            }

            TempData["Success"] = "Registration Successful!";

            return RedirectToAction(nameof(Login));
        }

        // GET: Authentication/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Authentication/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool result = await _authenticationService.LoginAsync(model);

            if (!result)
            {
                ModelState.AddModelError("", "Invalid Email or Password.");
                return View(model);
            }

            var user = await _userRepository.GetUserByEmailAsync(model.Email);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user!.UserId.ToString()),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Email, user.Email)
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Authentication");
        }
    }
}