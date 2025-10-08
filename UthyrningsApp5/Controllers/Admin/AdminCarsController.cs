using Microsoft.AspNetCore.Authorization;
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
using UthyrningsApp5.ViewModels;

namespace UthyrningsApp5.Controllers.Admin
{
    [Route("AdminCars")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminCarsController : Controller
    {
        private readonly IRepository<Car> _carRepo;

        public AdminCarsController(IRepository<Car> carRepo)
        {
            _carRepo = carRepo;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _carRepo.GetAllAsync();
            return View(cars);
        }

        // GET: /AdminCars/create
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View(new CarViewModel());
        }

        // POST: /AdminCars/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var car = new Car
            {
                Make = vm.Make,
                Model = vm.Model,
                PricePerDay = vm.PricePerDay,
                ImageUrls = vm.ImageUrlsCsv?
                                 .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(u => u.Trim())
                                 .ToList()
                             ?? new List<string>()
            };

            await _carRepo.AddAsync(car);
            await _carRepo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /AdminCars/edit/5
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _carRepo.GetByIdAsync(id);
            if (car == null)
                return NotFound();

            var vm = new CarViewModel
            {
                Id = car.Id,
                Make = car.Make,
                Model = car.Model,
                PricePerDay = car.PricePerDay,
                ImageUrlsCsv = string.Join(", ", car.ImageUrls)
            };
            return View(vm);
        }

        // POST: /AdminCars/edit/5
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarViewModel vm)
        {
            if (id != vm.Id || !ModelState.IsValid)
                return View(vm);

            var car = await _carRepo.GetByIdAsync(id);
            if (car == null)
                return NotFound();

            car.Make = vm.Make;
            car.Model = vm.Model;
            car.PricePerDay = vm.PricePerDay;
            car.ImageUrls = vm.ImageUrlsCsv?
                                 .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(u => u.Trim())
                                 .ToList()
                             ?? new List<string>();

            _carRepo.Update(car);
            await _carRepo.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: /AdminCars/delete/5
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _carRepo.GetByIdAsync(id);
            if (car != null)
            {
                _carRepo.Delete(car);
                await _carRepo.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
