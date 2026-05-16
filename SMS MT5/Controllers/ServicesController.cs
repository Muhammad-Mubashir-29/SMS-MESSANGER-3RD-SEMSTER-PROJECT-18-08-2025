using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS_MT5.Data;
using SMS_MT5.ViewModels;

namespace SMS_MT5.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ServicesController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var services = await _db.Services.AsNoTracking().ToListAsync();
            return View(services);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review([FromForm] int[] selectedServiceIds)
        {
            if (selectedServiceIds == null || selectedServiceIds.Length == 0)
            {
                TempData["Message"] = "Please select at least one service.";
                return RedirectToAction(nameof(Index));
            }

            var chosen = await _db.Services
                .Where(s => selectedServiceIds.Contains(s.Id))
                .ToListAsync();

            var vm = new ServiceReviewViewModel
            {
                SelectedServices = chosen,
                SelectedServiceIds = selectedServiceIds.ToList()
            };
            return View(vm);
        }
    }
}
