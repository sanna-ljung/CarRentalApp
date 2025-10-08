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
using UthyrningsApp5.Data.Repositories;
using UthyrningsApp5.Models;
using UthyrningsApp5.ViewModels;

namespace UthyrningsApp5.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerScheme", Policy = "CustomerOnly")]
    public class BookingsController : Controller
    {
        private readonly IRepository<Booking> _bookingRepo;
        private readonly IRepository<Car> _carRepo;

        public BookingsController(IRepository<Booking> bookingRepo,
                                  IRepository<Car> carRepo)
        {
            _bookingRepo = bookingRepo;
            _carRepo = carRepo;
        }

        // GET: /Bookings/Create?carId=5
        [HttpGet]
        public async Task<IActionResult> Create(int carId)
        {
            var car = await _carRepo.GetByIdAsync(carId);
            if (car == null) return NotFound();

            var vm = new BookingCreateViewModel
            {
                CarId = car.Id,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                ImageUrls = car.ImageUrls
            };
            return View(vm);
        }

        // POST: /Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel vm)
        {
            if (vm.EndDate <= vm.StartDate)
                ModelState.AddModelError(nameof(vm.EndDate), "Slutdatum måste vara efter startdatum");

            if (!ModelState.IsValid)
                return View(vm);

            var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var booking = new Booking
            {
                CarId = vm.CarId,
                CustomerId = customerId,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate
            };

            _bookingRepo.Add(booking);
            await _bookingRepo.SaveChangesAsync();
            return RedirectToAction("MyBookings");
        }

        // GET: /Bookings/MyBookings
        public async Task<IActionResult> MyBookings()
        {
            var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var bookings = await _bookingRepo.Query()
                               .Include(b => b.Car)
                               .Where(b => b.CustomerId == customerId)
                               .ToListAsync();
            return View(bookings);
        }

        // POST: /Bookings/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _bookingRepo.GetByIdAsync(id);
            if (booking != null)
            {
                _bookingRepo.Delete(booking);
                await _bookingRepo.SaveChangesAsync();
            }
            return RedirectToAction("MyBookings");
        }
    }
}
