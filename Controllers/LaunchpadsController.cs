using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RocketLaunchManager.Data;
using RocketLaunchManager.Models;

namespace RocketLaunchManager.Controllers
{
    public class LaunchpadsController : Controller
    {
        private readonly RocketLaunchDbContext _context;

        public LaunchpadsController(RocketLaunchDbContext context)
        {
            _context = context;
        }

        // GET: Launchpads
        public async Task<IActionResult> Index()
        {
            return View(await _context.Launchpads.ToListAsync());
        }

        // GET: Launchpads/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var launchpad = await _context.Launchpads
                .FirstOrDefaultAsync(m => m.Id == id);
            if (launchpad == null) return NotFound();

            return View(launchpad);
        }

        // GET: Launchpads/Create
        public IActionResult Create() => View();

        // POST: Launchpads/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Location,Capacity")] Launchpad launchpad)
        {
            if (ModelState.IsValid)
            {
                _context.Add(launchpad);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(launchpad);
        }

        // GET: Launchpads/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var launchpad = await _context.Launchpads.FindAsync(id);
            if (launchpad == null) return NotFound();
            return View(launchpad);
        }

        // POST: Launchpads/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Location,Capacity")] Launchpad launchpad)
        {
            if (id != launchpad.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(launchpad);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LaunchpadExists(launchpad.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(launchpad);
        }

        // GET: Launchpads/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var launchpad = await _context.Launchpads
                .FirstOrDefaultAsync(m => m.Id == id);
            if (launchpad == null) return NotFound();

            return View(launchpad);
        }

        // POST: Launchpads/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var launchpad = await _context.Launchpads.FindAsync(id);
            if (launchpad != null)
            {
                _context.Launchpads.Remove(launchpad);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LaunchpadExists(int id) => _context.Launchpads.Any(e => e.Id == id);
    }
}