using BabyMedicine.Data;
using BabyMedicine.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyMedicine.Controllers
{
    public class TemperatureController : Controller
    {
        private readonly BabyMedicineContext _context;

        public TemperatureController(BabyMedicineContext context)
        {
            _context = context;
        }

        // GET: Temperature
        public async Task<IActionResult> Index()
        {
            var records = await _context.TemperatureRecords
                .OrderByDescending(t => t.RecordedAt)
                .ToListAsync();
            
            return View(records);
        }

        // GET: Temperature/Create
        public IActionResult Create()
        {
            return View(new TemperatureRecord { RecordedAt = DateTime.Now });
        }

        // POST: Temperature/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Temperature,RecordedAt,Notes")] TemperatureRecord temperatureRecord)
        {
            if (ModelState.IsValid)
            {
                _context.Add(temperatureRecord);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(temperatureRecord);
        }

        // GET: Temperature/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var temperatureRecord = await _context.TemperatureRecords.FindAsync(id);
            if (temperatureRecord == null)
            {
                return NotFound();
            }
            return View(temperatureRecord);
        }

        // POST: Temperature/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Temperature,RecordedAt,Notes")] TemperatureRecord temperatureRecord)
        {
            if (id != temperatureRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(temperatureRecord);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TemperatureRecordExists(temperatureRecord.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(temperatureRecord);
        }

        // GET: Temperature/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var temperatureRecord = await _context.TemperatureRecords
                .FirstOrDefaultAsync(m => m.Id == id);
            if (temperatureRecord == null)
            {
                return NotFound();
            }

            return View(temperatureRecord);
        }

        // POST: Temperature/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var temperatureRecord = await _context.TemperatureRecords.FindAsync(id);
            if (temperatureRecord != null)
            {
                _context.TemperatureRecords.Remove(temperatureRecord);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        
        // GET: Temperature/Chart
        public async Task<IActionResult> Chart()
        {
            var records = await _context.TemperatureRecords
                .OrderBy(t => t.RecordedAt)
                .ToListAsync();
                
            ViewData["Title"] = "Temperature Chart";
            ViewData["SubTitle"] = "History of temperature readings";
            
            return View(records);
        }

        private bool TemperatureRecordExists(int id)
        {
            return _context.TemperatureRecords.Any(e => e.Id == id);
        }
    }
}