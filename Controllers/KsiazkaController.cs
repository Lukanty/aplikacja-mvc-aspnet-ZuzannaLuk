
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Models;
using App.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

public class KsiazkaController : Controller
{
    private readonly ApplicationDbContext _context;

    public KsiazkaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string sortOrder, string searchString)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["CurrentFilter"] = searchString;

        ViewData["TitleSortParm"] =
            String.IsNullOrEmpty(sortOrder) ? "tytul_desc" : "";

        ViewData["AuthorSortParm"] =
            sortOrder == "autor" ? "autor_desc" : "autor";

        ViewData["YearSortParm"] =
            sortOrder == "rok" ? "rok_desc" : "rok";

        var ksiazki = _context.Ksiazka
            .Include(k => k.Autor)
            .AsQueryable();

        if (!String.IsNullOrWhiteSpace(searchString))
        {
            ksiazki = ksiazki.Where(k =>
                k.Tytul.Contains(searchString) ||
                k.Autor.Imie.Contains(searchString) ||
                k.Autor.Nazwisko.Contains(searchString));
        }

        switch (sortOrder)
        {
            case "tytul_desc":
                ksiazki = ksiazki.OrderByDescending(k => k.Tytul);
                break;

            case "autor":
                ksiazki = ksiazki
                    .OrderBy(k => k.Autor.Nazwisko)
                    .ThenBy(k => k.Autor.Imie);
                break;

            case "autor_desc":
                ksiazki = ksiazki
                    .OrderByDescending(k => k.Autor.Nazwisko)
                    .ThenByDescending(k => k.Autor.Imie);
                break;

            case "rok":
                ksiazki = ksiazki.OrderBy(k => k.RokWydania);
                break;

            case "rok_desc":
                ksiazki = ksiazki.OrderByDescending(k => k.RokWydania);
                break;

            default:
                ksiazki = ksiazki.OrderBy(k => k.Tytul);
                break;
        }

        return View(await ksiazki.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var ksiazka = await _context.Ksiazka
            .Include(k => k.Autor)
            .Include(k => k.Egzemplarze)
                .ThenInclude(e => e.Wypozyczenia)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (ksiazka == null)
            return NotFound();

        return View(ksiazka);
    }

    [Authorize(Roles = "Bibliotekarz")]
    public IActionResult Create()
    {
        PopulateAutors();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Create(
        [Bind("Id,Tytul,RokWydania,LiczbaStron,Gatunek,Jezyk,AutorId")]
        Ksiazka ksiazka)
    {
        if (ksiazka.AutorId > 0 &&
            !await _context.Autor.AnyAsync(a => a.Id == ksiazka.AutorId))
        {
            ModelState.AddModelError(
                nameof(Ksiazka.AutorId),
                "Wybrany autor nie istnieje.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(ksiazka);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        PopulateAutors(ksiazka.AutorId);
        return View(ksiazka);
    }

    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var ksiazka = await _context.Ksiazka.FindAsync(id);

        if (ksiazka == null)
            return NotFound();

        PopulateAutors(ksiazka.AutorId);
        return View(ksiazka);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,Tytul,RokWydania,LiczbaStron,Gatunek,Jezyk,AutorId")]
        Ksiazka ksiazka)
    {
        if (id != ksiazka.Id)
            return NotFound();

        if (ksiazka.AutorId > 0 &&
            !await _context.Autor.AnyAsync(a => a.Id == ksiazka.AutorId))
        {
            ModelState.AddModelError(
                nameof(Ksiazka.AutorId),
                "Wybrany autor nie istnieje.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ksiazka);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KsiazkaExists(ksiazka.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        PopulateAutors(ksiazka.AutorId);
        return View(ksiazka);
    }

    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var ksiazka = await _context.Ksiazka
            .Include(k => k.Autor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (ksiazka == null)
            return NotFound();

        return View(ksiazka);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var ksiazka = await _context.Ksiazka.FindAsync(id);

        if (ksiazka != null)
            _context.Ksiazka.Remove(ksiazka);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void PopulateAutors(int? selectedAutorId = null)
    {
        var autorzy = _context.Autor
            .OrderBy(a => a.Nazwisko)
            .ThenBy(a => a.Imie)
            .Select(a => new
            {
                a.Id,
                Nazwa = a.Imie + " " + a.Nazwisko
            })
            .ToList();

        ViewData["AutorId"] =
            new SelectList(autorzy, "Id", "Nazwa", selectedAutorId);
    }

    private bool KsiazkaExists(int? id)
    {
        return _context.Ksiazka.Any(e => e.Id == id);
    }
}
