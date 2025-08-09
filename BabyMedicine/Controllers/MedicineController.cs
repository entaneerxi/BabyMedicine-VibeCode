using BabyMedicine.Data;
using BabyMedicine.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BabyMedicine.Controllers
{
    public class MedicineController : Controller
    {
        private readonly BabyMedicineContext _context;

        public MedicineController(BabyMedicineContext context)
        {
            _context = context;
        }

        // GET: Medicine
        public async Task<IActionResult> Index()
        {
            var records = await _context.MedicineRecords
                .OrderByDescending(m => m.AdministeredAt)
                .ToListAsync();
            
            return View(records);
        }

        // GET: Medicine/Create
        public IActionResult Create()
        {
            return View(new MedicineRecord { AdministeredAt = DateTime.Now });
        }

        // POST: Medicine/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MedicineName,Dosage,AdministeredAt,DurationHours,Notes")] MedicineRecord medicineRecord)
        {
            if (ModelState.IsValid)
            {
                _context.Add(medicineRecord);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(medicineRecord);
        }

        // GET: Medicine/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicineRecord = await _context.MedicineRecords.FindAsync(id);
            if (medicineRecord == null)
            {
                return NotFound();
            }
            return View(medicineRecord);
        }

        // POST: Medicine/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MedicineName,Dosage,AdministeredAt,DurationHours,Notes")] MedicineRecord medicineRecord)
        {
            if (id != medicineRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicineRecord);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicineRecordExists(medicineRecord.Id))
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
            return View(medicineRecord);
        }

        // GET: Medicine/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicineRecord = await _context.MedicineRecords
                .FirstOrDefaultAsync(m => m.Id == id);
            if (medicineRecord == null)
            {
                return NotFound();
            }

            return View(medicineRecord);
        }

        // POST: Medicine/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicineRecord = await _context.MedicineRecords.FindAsync(id);
            if (medicineRecord != null)
            {
                _context.MedicineRecords.Remove(medicineRecord);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Medicine/ActiveMedicines
        public async Task<IActionResult> ActiveMedicines()
        {
            var currentTime = DateTime.Now;
            var activeMedicines = await _context.MedicineRecords
                .Where(m => m.AdministeredAt.AddHours(m.DurationHours) > currentTime)
                .OrderBy(m => m.AdministeredAt.AddHours(m.DurationHours))
                .ToListAsync();
                
            ViewData["Title"] = "Active Medicines";
            ViewData["SubTitle"] = "Medicines that are currently active";
            
            return View(activeMedicines);
        }

        private bool MedicineRecordExists(int id)
        {
            return _context.MedicineRecords.Any(e => e.Id == id);
        }
    }
}