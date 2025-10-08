using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UthyrningsApp5.Data;
using UthyrningsApp5.Data.Repositories;
using UthyrningsApp5.Models;

namespace UthyrningsApp5.Controllers
{
    public class CarsController : Controller
    {
        private readonly IRepository<Car> _carRepo;
        public CarsController(IRepository<Car> carRepo)
        {
            _carRepo = carRepo;
        }

        // GET: /Cars?search=
        public async Task<IActionResult> Index(string search)
        {
            var cars = await _carRepo.GetAllAsync();
            if (!string.IsNullOrEmpty(search))
                cars = cars.Where(c => 
                c.Make.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                c.Model.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            return View(cars);
        }

        // GET: /Cars/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var car = (await _carRepo.GetAllAsync())
                              .FirstOrDefault(c => c.Id == id);
            if (car == null) return NotFound();
            return View(car);
        }
    }
}
