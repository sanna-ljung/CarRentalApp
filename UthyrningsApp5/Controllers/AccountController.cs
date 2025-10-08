using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using UthyrningsApp5.Models;
using UthyrningsApp5.ViewModels;
using UthyrningsApp5.Data;

namespace UthyrningsApp5.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = "/")
        {
            var vm = new LoginViewModel
            {
                ReturnUrl = returnUrl
            };
            return View(vm);
        }

        //POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _context.Customers.FirstOrDefault(c => c.Email == model.Email && c.Password == model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Fel email eller lösenord");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim("IsAdmin", "false")
            };
            var identity = new ClaimsIdentity(claims, "CustomerScheme");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CustomerScheme", principal);
            return Redirect(model.ReturnUrl ?? "/");
        }

        //GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var newUser = new Customer
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Password = model.Password
            };
            _context.Customers.Add(newUser);
            await _context.SaveChangesAsync();

            // Direkt login efter registrering
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, newUser.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{newUser.FirstName} {newUser.LastName}"),
                new Claim("IsAdmin", "false")
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "CustomerScheme"));
            await HttpContext.SignInAsync("CustomerScheme", principal);

            return RedirectToAction("Index", "Home");
        }

        //POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CustomerScheme");
            return RedirectToAction("Index", "Home");
        }
    }
}