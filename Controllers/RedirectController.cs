using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class RedirectController : Controller
{
    private readonly AppDbContext _db;

    public RedirectController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/{shortCode}")]
    public async Task<IActionResult> RedirectToLong(string shortCode)
    {
        // игнорируем служебные запросы браузера, чтобы не засорять бд лишними запросами
        if (string.IsNullOrWhiteSpace(shortCode) || shortCode == "favicon.ico")
            return NotFound();

        var mapping = await _db.UrlMappings
            .FirstOrDefaultAsync(u => u.ShortCode == shortCode);

        if (mapping == null) return NotFound();

        // чтобы не делать лишний update при каждом переходе
        mapping.ClickCount++;
        await _db.SaveChangesAsync();

        return Redirect(mapping.LongUrl);
    }
}
