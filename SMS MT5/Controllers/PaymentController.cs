using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS_MT5.Data;
using SMS_MT5.Models;
using SMS_MT5.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SMS_MT5.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _db;  
        public PaymentController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout([FromForm] List<int> selectedServiceIds)
        {
            var services = await _db.Services
                .Where(s => selectedServiceIds.Contains(s.Id))
                .ToListAsync();

            var vm = new CheckoutViewModel
            {
                SelectedServiceIds = selectedServiceIds,
                Amount = services.Sum(s => s.Price)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(CheckoutViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.CardNumber) ||
                string.IsNullOrWhiteSpace(vm.Expiry) ||
                string.IsNullOrWhiteSpace(vm.CVV))
            {
                ModelState.AddModelError("", "Enter test card details.");
                return View("Checkout", vm);
            }

            int userId = 1; 

            foreach (var sid in vm.SelectedServiceIds.Distinct())
            {
                _db.UserServices.Add(new UserService
                {
                    UserId = userId,
                    ServiceId = sid,
                    Status = "Active",
                    ActivationDate = DateTime.UtcNow
                });
            }
            await _db.SaveChangesAsync(); 

            var names = await _db.Services
                .Where(s => vm.SelectedServiceIds.Contains(s.Id))
                .Select(s => s.Name)
                .ToListAsync();

            ViewBag.Amount = vm.Amount;
            return View("Success", names);
        }
    }
}
