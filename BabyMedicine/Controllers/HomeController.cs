using System.Diagnostics;
using BabyMedicine.Models;
using BabyMedicine.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyMedicine.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BabyMedicineContext _context;

        public HomeController(ILogger<HomeController> logger, BabyMedicineContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                LastTemperature = await _context.TemperatureRecords
                    .OrderByDescending(t => t.RecordedAt)
                    .FirstOrDefaultAsync(),

                RecentTemperatures = await _context.TemperatureRecords
                    .OrderByDescending(t => t.RecordedAt)
                    .Take(5)
                    .ToListAsync(),

                ActiveMedicines = await _context.MedicineRecords
                    .Where(m => m.AdministeredAt.AddHours(m.DurationHours) > DateTime.Now)
                    .OrderBy(m => m.AdministeredAt.AddHours(m.DurationHours))
                    .ToListAsync(),

                RecentMedicines = await _context.MedicineRecords
                    .OrderByDescending(m => m.AdministeredAt)
                    .Take(5)
                    .ToListAsync()
            };

            ViewData["Title"] = "Dashboard";
            ViewData["SubTitle"] = "Overview of baby's health";

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
