using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RocketLaunchManager.Data;
using RocketLaunchManager.Models;

public class RocketsController : Controller
{
    private readonly RocketLaunchDbContext _context;
    private readonly IWebHostEnvironment _hostEnvironment;

    public RocketsController(RocketLaunchDbContext context, IWebHostEnvironment hostEnvironment)
    {
        _context = context;
        _hostEnvironment = hostEnvironment;
    }

    // GET: Rockets
    public async Task<IActionResult> Index(int page = 1, int pageSize = 20)
    {
        var totalRockets = await _context.Rockets.CountAsync();

        var rockets = await _context.Rockets
            .OrderBy(r => r.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new Rocket
            {
                Id = r.Id,
                Name = r.Name,
                Manufacturer = r.Manufacturer,
                Height = r.Height,
                Diameter = r.Diameter,
                Weight = r.Weight,
                ImageUrl = r.ImageUrl
            })
            .ToListAsync();

        ViewData["TotalRockets"] = totalRockets;
        ViewData["Page"] = page;
        ViewData["PageSize"] = pageSize;

        return View(rockets);
    }

    // GET: Rockets/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Rockets/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Rocket rocket, IFormFile? imageFile)
    {
        if (ModelState.IsValid)
        {
            // Handle file upload
            if (imageFile != null && imageFile.Length > 0)
            {
                var uploads = Path.Combine(_hostEnvironment.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                rocket.ImageUrl = "/uploads/" + fileName;
            }

            _context.Add(rocket);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(rocket);
    }

    // GET: Rockets/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var rocket = await _context.Rockets.FindAsync(id);
        if (rocket == null) return NotFound();

        return View(rocket);
    }

    // POST: Rockets/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Rocket rocket, IFormFile? imageFile)
    {
        if (id != rocket.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploads = Path.Combine(_hostEnvironment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);

                    var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    rocket.ImageUrl = "/uploads/" + fileName;
                }

                _context.Update(rocket);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RocketExists(rocket.Id))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }

        return View(rocket);
    }

    // GET: Rockets/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var rocket = await _context.Rockets.FindAsync(id);
        if (rocket == null) return NotFound();
        return View(rocket);
    }

    // POST: Rockets/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var rocket = await _context.Rockets.FindAsync(id);
        if (rocket != null) _context.Rockets.Remove(rocket);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool RocketExists(int id) => _context.Rockets.Any(e => e.Id == id);

    // GET: Rockets/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var rocket = await _context.Rockets
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rocket == null) return NotFound();

        return View(rocket);
    }
}