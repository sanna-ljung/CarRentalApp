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

namespace UthyrningsApp5.Controllers.Admin
{
    [Route("admin/customers")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminCustomersController : Controller
    {
        private readonly IRepository<Customer> _customerRepo;
        public AdminCustomersController(IRepository<Customer> customerRepo)
        {
            _customerRepo = customerRepo;
        }

        //GET: AdminCustomers
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var customers = await _customerRepo.GetAllAsync();
            return View(customers);
        }

        //GET: AdminCustomers/create
        [HttpGet("create")]
        public IActionResult Create() 
        {
            return View();
        }

        //POST: AdminCustomers/create
        [HttpPost("create")]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);
            _customerRepo.Add(customer);
            await _customerRepo.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        //GET: AdminCustomers/edit
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _customerRepo.GetByIdAsync(id));
        }

        //POST: AdminCustomers/edit
        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.Id || !ModelState.IsValid)
                return View(customer);

            _customerRepo.Update(customer);
            await Task.Run(() => _customerRepo.SaveChanges());

            return RedirectToAction("Index");
        }

        //`GET: AdminCustomers/delete
        [HttpGet("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);  // till vyn med "är du säker?"
        }

        //POST: AdminCustomers/delete
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")] // för att undvika konflikt med GET metod med samma namn
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);
            if (customer != null)
            {
                _customerRepo.Delete(customer);
                await _customerRepo.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
