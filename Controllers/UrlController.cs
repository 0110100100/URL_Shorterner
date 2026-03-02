using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class UrlController : Controller
{
    private readonly AppDbContext _db;
    private readonly ShortCodeGenerator _generator;

    public UrlController(AppDbContext db, ShortCodeGenerator generator)
    {
        _db = db;
        _generator = generator;
    }

    public async Task<IActionResult> Index()
    {
        var urls = await _db.UrlMappings.ToListAsync();
        return View(urls);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string longUrl)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(longUrl))
            return RedirectToAction("Index");

        // отсекает случаи когда пользователь вводит "google" вместо "https://google.com"
        if (!Uri.TryCreate(longUrl, UriKind.Absolute, out _))
        {
            TempData["Error"] = "Некорректный формат URL";
            return RedirectToAction("Index");
        }

        var mapping = new UrlMapping
        {
            LongUrl = longUrl,
            ShortCode = _generator.Generate(),
            // UTC чтобы избежать проблем с часовыми поясами при хранении в БД
            CreatedAt = DateTime.UtcNow,
            ClickCount = 0
        };

        _db.UrlMappings.Add(mapping);
        await _db.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var mapping = await _db.UrlMappings.FindAsync(id);
        if (mapping == null) return NotFound();
        return View(mapping);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, string longUrl)
    {
        if (!Uri.TryCreate(longUrl, UriKind.Absolute, out _))
        {
            TempData["Error"] = "Некорректный формат URL";
            return RedirectToAction("Edit", new { id });
        }

        var mapping = await _db.UrlMappings.FindAsync(id);
        if (mapping == null) return NotFound();

        mapping.LongUrl = longUrl;
        await _db.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var mapping = await _db.UrlMappings.FindAsync(id);
        if (mapping != null)
        {
            _db.UrlMappings.Remove(mapping);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}