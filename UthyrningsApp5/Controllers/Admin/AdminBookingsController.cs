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
    [Route("admin/bookings")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminBookingsController : Controller
    {
        private readonly IRepository<Booking> _bookingRepo;
        private readonly IRepository<Car> _carRepo;
        private readonly IRepository<Customer> _customerRepo;

        public AdminBookingsController(
            IRepository<Booking> bookingRepo,
            IRepository<Car> carRepo,
            IRepository<Customer> customerRepo)
        {
            _bookingRepo = bookingRepo;
            _carRepo = carRepo;
            _customerRepo = customerRepo;
        }

        //GET: AdminBookings
        //Hämta alla bokningar med bil och kund info
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingRepo.Query()
                .Include(b => b.Car)
                .Include(b => b.Customer)
                .ToListAsync();
            return View(bookings);
        }

        //GET: AdminBookings/Create
        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            var cars = await _carRepo.GetAllAsync();
            var customers = await _customerRepo.GetAllAsync();

            var vm = new BookingCreateViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                Cars = cars
                    .Select(c => new SelectListItem($"{c.Make} {c.Model}", c.Id.ToString()))
                    .ToList(),
                Customers = customers
                    .Select(c => new SelectListItem($"{c.FirstName} {c.LastName}", c.Id.ToString()))
                    .ToList()
            };
            return View(vm);
        }

        // POST: admin/bookings/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel vm)
        {
            if (vm.EndDate <= vm.StartDate)
                ModelState.AddModelError(nameof(vm.EndDate), "Slutdatum måste vara efter startdatum.");

            if (!ModelState.IsValid)
            {
                var cars = await _carRepo.GetAllAsync();
                vm.Cars = cars.Select(c => new SelectListItem($"{c.Make} {c.Model}", c.Id.ToString()))
                              .ToList();

                var customers = await _customerRepo.GetAllAsync();
                vm.Customers = customers.Select(c => new SelectListItem($"{c.FirstName} {c.LastName}", c.Id.ToString()))
                                        .ToList();

                return View(vm);
            }

            var booking = new Booking
            {
                CarId = vm.CarId,
                CustomerId = vm.CustomerId,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate
            };

            await _bookingRepo.AddAsync(booking);
            await _bookingRepo.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        //GET: AdminBookings/Edit/5
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _bookingRepo.Query()
                .Include(b => b.Car)
                .Include(b => b.Customer)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            var vm = new BookingEditViewModel
            {
                Id = booking.Id,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate
            };

            return View(vm);
        }

        //POST: AdminBookings/Edit/5
        // Validera och uppdatera bokning
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookingEditViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            // egen validering
            if (vm.EndDate <= vm.StartDate)
                ModelState.AddModelError(nameof(vm.EndDate), "Slutdatum måste vara efter startdatum.");

            if (!ModelState.IsValid)
                return View(vm);

            // Hämta existerande bokning
            var booking = await _bookingRepo.GetByIdAsync(id);
            booking.StartDate = vm.StartDate;
            booking.EndDate = vm.EndDate;

            _bookingRepo.Update(booking);
            await _bookingRepo.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        //POST: AdminBookings/Delete/5
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _bookingRepo.GetByIdAsync(id);
            if (booking != null)
            {
                _bookingRepo.Delete(booking);
                await _bookingRepo.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
