// Controllers/LaunchesController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RocketLaunchManager.Data;
using RocketLaunchManager.Models;
using RocketLaunchManager.ViewModels;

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
            var launches = await _context.Launches
                .Include(l => l.Rocket)
                .Include(l => l.Launchpad)
                .OrderBy(l => l.LaunchTime)
                .ToListAsync();

            return View(launches);
        }

        // GET: Launches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var launch = await _context.Launches
                .Include(l => l.Rocket)
                .Include(l => l.Launchpad)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (launch == null) return NotFound();

            return View(launch);
        }

        // GET: Launches/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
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

            PopulateDropdowns(launch.RocketId, launch.LaunchpadId);
            return View(launch);
        }

        // GET: Launches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var launch = await _context.Launches.FindAsync(id);
            if (launch == null) return NotFound();

            PopulateDropdowns(launch.RocketId, launch.LaunchpadId);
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

            PopulateDropdowns(launch.RocketId, launch.LaunchpadId);
            return View(launch);
        }

        // GET: Launches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var launch = await _context.Launches
                .Include(l => l.Rocket)
                .Include(l => l.Launchpad)
                .FirstOrDefaultAsync(l => l.Id == id);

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

        // GET: Launches/Search
        public async Task<IActionResult> Search(
            int? rocketId,
            int? launchpadId,
            LaunchStatus? status,
            DateTime? dateFrom,
            DateTime? dateTo)
        {
            var query = _context.Launches
                .Include(l => l.Rocket)
                .Include(l => l.Launchpad)
                .AsQueryable();

            if (rocketId.HasValue)
                query = query.Where(l => l.RocketId == rocketId.Value);

            if (launchpadId.HasValue)
                query = query.Where(l => l.LaunchpadId == launchpadId.Value);

            if (status.HasValue)
                query = query.Where(l => l.Status == status.Value);

            if (dateFrom.HasValue)
                query = query.Where(l => l.LaunchTime >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(l => l.LaunchTime <= dateTo.Value.AddDays(1)); // inclusive end date

            var vm = new LaunchSearchViewModel
            {
                RocketId    = rocketId,
                LaunchpadId = launchpadId,
                Status      = status,
                DateFrom    = dateFrom,
                DateTo      = dateTo,
                Results     = await query.OrderBy(l => l.LaunchTime).ToListAsync(),
                Rockets     = new SelectList(
                                  await _context.Rockets.OrderBy(r => r.Name).ToListAsync(),
                                  "Id", "Name", rocketId),
                Launchpads  = new SelectList(
                                  await _context.Launchpads.OrderBy(p => p.Name).ToListAsync(),
                                  "Id", "Name", launchpadId),
                Statuses    = new SelectList(
                                  Enum.GetValues<LaunchStatus>()
                                      .Select(s => new { Value = (int)s, Text = s.ToString() }),
                                  "Value", "Text", (int?)status)
            };

            return View(vm);
        }

        // -------------------------
        // Helpers
        // -------------------------

        private bool LaunchExists(int id) => _context.Launches.Any(e => e.Id == id);

        private void PopulateDropdowns(object? selectedRocket = null, object? selectedLaunchpad = null)
        {
            ViewBag.RocketId = new SelectList(
                _context.Rockets.OrderBy(r => r.Name).ToList(),
                "Id", "Name", selectedRocket);

            ViewBag.LaunchpadId = new SelectList(
                _context.Launchpads.OrderBy(p => p.Name).ToList(),
                "Id", "Name", selectedLaunchpad);

            ViewBag.StatusList = new SelectList(
                Enum.GetValues<LaunchStatus>()
                    .Select(s => new { Value = (int)s, Text = s.ToString() }),
                "Value", "Text");
        }
    }
}