using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RocketLaunchManager.Data;
using RocketLaunchManager.Models;

namespace RocketLaunchManager.Controllers
{
    public class LaunchesController : Controller
    {
        private readonly RocketLaunchDbContext _context;

        public LaunchesController(RocketLaunchDbContext context)
        {
            _context = context;
        }

        // GET: Launches
        public async Task<IActionResult> Index()
        {
            var launches = _context.Launches
                .Include(l => l.Rocket)
                .Include(l => l.Launchpad);
            return View(await launches.ToListAsync());
        }

        // GET: Launches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var launch = await _context.Launches
                .Include(l => l.Rocket)
                .Include(l => l.Launchpad)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (launch == null) return NotFound();
            return View(launch);
        }

        // GET: Launches/Create
        public IActionResult Create()
        {
            ViewData["RocketId"] = new SelectList(_context.Rockets, "Id", "Name");
            ViewData["LaunchpadId"] = new SelectList(_context.Launchpads, "Id", "Name");
            return View();
        }

        // POST: Launches/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RocketId,LaunchpadId,LaunchTime,Status")] Launch launch)
        {
            if (ModelState.IsValid)
            {
                _context.Add(launch);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RocketId"] = new SelectList(_context.Rockets, "Id", "Name", launch.RocketId);
            ViewData["LaunchpadId"] = new SelectList(_context.Launchpads, "Id", "Name", launch.LaunchpadId);
            return View(launch);
        }

        // GET: Launches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var launch = await _context.Launches.FindAsync(id);
            if (launch == null) return NotFound();

            ViewData["RocketId"] = new SelectList(_context.Rockets, "Id", "Name", launch.RocketId);
            ViewData["LaunchpadId"] = new SelectList(_context.Launchpads, "Id", "Name", launch.LaunchpadId);
            return View(launch);
        }

        // POST: Launches/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RocketId,LaunchpadId,LaunchTime,Status")] Launch launch)
        {
            if (id != launch.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(launch);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LaunchExists(launch.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["RocketId"] = new SelectList(_context.Rockets, "Id", "Name", launch.RocketId);
            ViewData["LaunchpadId"] = new SelectList(_context.Launchpads, "Id", "Name", launch.LaunchpadId);
            return View(launch);
        }

        // GET: Launches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var launch = await _context.Launches
                .Include(l => l.Rocket)
                .Include(l => l.Launchpad)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (launch == null) return NotFound();
            return View(launch);
        }

        // POST: Launches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var launch = await _context.Launches.FindAsync(id);
            if (launch != null)
            {
                _context.Launches.Remove(launch);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LaunchExists(int id) => _context.Launches.Any(e => e.Id == id);
    }
}