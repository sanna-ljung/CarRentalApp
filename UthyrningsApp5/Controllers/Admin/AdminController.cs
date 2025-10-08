using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using UthyrningsApp5.Data;
using UthyrningsApp5.Models;
using UthyrningsApp5.ViewModels;

namespace UthyrningsApp5.Controllers.Admin
{
    [Route("admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: Admin/Login
        [HttpGet("/admin/login")]
        public IActionResult Login()
        {
            return View();
        }

        //POST: Admin/Login
        [HttpPost("/admin/login")]
        public async Task<IActionResult> Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var admin = _context.Admins.FirstOrDefault(a => a.Email == model.Email && a.Password == model.Password);
            if (admin == null)
            {
                ModelState.AddModelError("", "Fel email eller lösenord");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{admin.FirstName} {admin.LastName}"),
                new Claim("IsAdmin", "true")
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "AdminScheme"));
            await HttpContext.SignInAsync("AdminScheme", principal);

            return RedirectToAction("Dashboard");
        }

        //GET: Admin/dashboard
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("/admin/dashboard")]
        public IActionResult Dashboard()
        {
            //lista bilar, kunder bokningar
            return View();
        }

        //GET: Admin/logout
        [Authorize(Policy = "AdminOnly")]
        [HttpPost("/admin/logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminScheme");
            return RedirectToAction("Login");
        }
    }
}
