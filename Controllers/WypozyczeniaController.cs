
using System.Security.Claims;
using App.Data;
using App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

[Authorize]
public class WypozyczeniaController : Controller
{
    private const int LimitAktywnychWypozyczen = 3;
    private readonly ApplicationDbContext _context;

    public WypozyczeniaController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Index
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var czyBibliotekarz = User.IsInRole("Bibliotekarz");

        var query = _context.Wypozyczenia
            .Include(w => w.Egzemplarz)
                .ThenInclude(e => e!.Ksiazka)
                    .ThenInclude(k => k!.Autor)
            .Include(w => w.User)
            .Where(w => w.DataZwrotu == null);

        if (!czyBibliotekarz)
            query = query.Where(w => w.UserId == userId);

        var wypozyczenia = await query
            .OrderBy(w => w.DataWypozyczenia)
            .ToListAsync();

        ViewData["CzyBibliotekarz"] = czyBibliotekarz;

        return View(wypozyczenia);
    }

    // GET: Details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var wypozyczenie = await _context.Wypozyczenia
            .Include(w => w.User)
            .Include(w => w.Egzemplarz)
                .ThenInclude(e => e!.Ksiazka)
                    .ThenInclude(k => k!.Autor)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wypozyczenie == null)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (wypozyczenie.UserId != userId &&
            !User.IsInRole("Bibliotekarz"))
            return Forbid();

        return View(wypozyczenie);
    }

    // GET: Create
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Create()
    {
        await ZaladujListy();
        return View();
    }

    // POST: Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Create(
        string userId, int egzemplarzId)
    {
        var egzemplarz = await _context.Egzemplarz
            .Include(e => e.Ksiazka)
            .Include(e => e.Wypozyczenia)
            .FirstOrDefaultAsync(e => e.Id == egzemplarzId);

        if (egzemplarz == null)
            return NotFound();

        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            TempData["Error"] = "Nie znaleziono użytkownika.";
            await ZaladujListy(userId, egzemplarzId);
            return View();
        }

        if (egzemplarz.Wypozyczenia.Any(w => w.DataZwrotu == null))
        {
            TempData["Error"] = "Ten egzemplarz jest już wypożyczony.";
            await ZaladujListy(userId, egzemplarzId);
            return View();
        }

        var aktywne = await _context.Wypozyczenia
            .CountAsync(w => w.UserId == userId && w.DataZwrotu == null);

        if (aktywne >= LimitAktywnychWypozyczen)
        {
            TempData["Error"] = "Użytkownik osiągnął limit 3 wypożyczeń.";
            await ZaladujListy(userId, egzemplarzId);
            return View();
        }

        _context.Wypozyczenia.Add(new Wypozyczenia
        {
            UserId = userId,
            EgzemplarzId = egzemplarzId,
            DataWypozyczenia = DateTime.Now
        });

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Edit
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var wypozyczenie = await _context.Wypozyczenia
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wypozyczenie == null)
            return NotFound();

        await ZaladujListy(
            wypozyczenie.UserId,
            wypozyczenie.EgzemplarzId);

        return View(wypozyczenie);
    }

    // POST: Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Edit(
        int id, string userId, int egzemplarzId,
        DateTime dataWypozyczenia, DateTime? dataZwrotu)
    {
        var wypozyczenie = await _context.Wypozyczenia
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wypozyczenie == null)
            return NotFound();

        var user = await _context.Users.FindAsync(userId);
        var egzemplarz = await _context.Egzemplarz.FindAsync(egzemplarzId);

        if (user == null || egzemplarz == null)
        {
            await ZaladujListy(userId, egzemplarzId);
            return View(wypozyczenie);
        }

        if (dataZwrotu == null)
        {
            var zajety = await _context.Wypozyczenia.AnyAsync(w =>
                w.EgzemplarzId == egzemplarzId &&
                w.Id != id &&
                w.DataZwrotu == null);

            if (zajety)
            {
                TempData["Error"] = "Ten egzemplarz jest już wypożyczony.";
                await ZaladujListy(userId, egzemplarzId);
                return View(wypozyczenie);
            }

            var aktywne = await _context.Wypozyczenia.CountAsync(w =>
                w.UserId == userId &&
                w.Id != id &&
                w.DataZwrotu == null);

            if (aktywne >= LimitAktywnychWypozyczen)
            {
                TempData["Error"] = "Użytkownik osiągnął limit 3 wypożyczeń.";
                await ZaladujListy(userId, egzemplarzId);
                return View(wypozyczenie);
            }
        }

        wypozyczenie.UserId = userId;
        wypozyczenie.EgzemplarzId = egzemplarzId;
        wypozyczenie.DataWypozyczenia = dataWypozyczenia;
        wypozyczenie.DataZwrotu = dataZwrotu;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Delete
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var wypozyczenie = await _context.Wypozyczenia
            .Include(w => w.User)
            .Include(w => w.Egzemplarz)
                .ThenInclude(e => e!.Ksiazka)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wypozyczenie == null)
            return NotFound();

        return View(wypozyczenie);
    }

    // POST: Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var wypozyczenie = await _context.Wypozyczenia
            .FindAsync(id);

        if (wypozyczenie != null)
        {
            _context.Wypozyczenia.Remove(wypozyczenie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // Wypożyczanie przez użytkownika
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Wypozycz(int? id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        if (id == null)
            return NotFound();

        var ksiazka = await _context.Ksiazka
            .FirstOrDefaultAsync(k => k.Id == id);

        if (ksiazka == null)
            return NotFound();

        var aktywne = await _context.Wypozyczenia
            .CountAsync(w => w.UserId == userId && w.DataZwrotu == null);

        if (aktywne >= LimitAktywnychWypozyczen)
        {
            TempData["Error"] = "Osiągnięto limit 3 aktywnych wypożyczeń.";
            return RedirectToAction("Details", "Ksiazka", new { id });
        }

        var egzemplarz = await _context.Egzemplarz
            .Where(e => e.KsiazkaId == id)
            .Where(e => !e.Wypozyczenia.Any(w => w.DataZwrotu == null))
            .FirstOrDefaultAsync();

        if (egzemplarz == null)
        {
            TempData["Error"] = "Brak dostępnych egzemplarzy.";
            return RedirectToAction("Details", "Ksiazka", new { id });
        }

        _context.Wypozyczenia.Add(new Wypozyczenia
        {
            UserId = userId,
            EgzemplarzId = egzemplarz.Id,
            DataWypozyczenia = DateTime.Now
        });

        await _context.SaveChangesAsync();

        TempData["Success"] =
            $"Wypożyczono „{ksiazka.Tytul}”.";

        return RedirectToAction("Details", "Ksiazka", new { id });
    }

    // Zwrot
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Zwrot(int? id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        if (id == null)
            return NotFound();

        var wypozyczenie = await _context.Wypozyczenia
            .Include(w => w.Egzemplarz)
                .ThenInclude(e => e!.Ksiazka)
            .FirstOrDefaultAsync(w => w.Id == id);

        if (wypozyczenie == null)
            return NotFound();

        if (wypozyczenie.UserId != userId &&
            !User.IsInRole("Bibliotekarz"))
            return Forbid();

        if (wypozyczenie.DataZwrotu != null)
        {
            TempData["Error"] = "To wypożyczenie zostało już zwrócone.";
            return RedirectToAction(nameof(Index));
        }

        wypozyczenie.DataZwrotu = DateTime.Now;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Książka została zwrócona.";

        return RedirectToAction(nameof(Index));
    }

    // Listy do formularzy
    private async Task ZaladujListy(
        string? userId = null, int? egzemplarzId = null)
    {
        ViewBag.UserId = new SelectList(
            await _context.Users.ToListAsync(),
            "Id", "Email", userId);

        ViewBag.EgzemplarzId = new SelectList(
            await _context.Egzemplarz
                .Include(e => e.Ksiazka)
                .Select(e => new
                {
                    e.Id,
                    Nazwa = e.Sygnatura + " - " + e.Ksiazka!.Tytul
                })
                .ToListAsync(),
            "Id", "Nazwa", egzemplarzId);
    }
}
