
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App.Models;
using App.Data;
using Microsoft.AspNetCore.Authorization;

public class AutorController : Controller
{
    private readonly ApplicationDbContext _context;

    public AutorController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: AUTORS
    [Authorize(Roles = "Bibliotekarz,Czytelnik")]
    public async Task<IActionResult> Index(string sortOrder, string searchString)
    {
        ViewData["CurrentSort"] = sortOrder;
        ViewData["CurrentFilter"] = searchString;

        ViewData["ImieSortParm"] =
            String.IsNullOrEmpty(sortOrder) ? "imie_desc" : "";

        ViewData["NazwiskoSortParm"] =
            sortOrder == "nazwisko" ? "nazwisko_desc" : "nazwisko";

        var autorzy = _context.Autor.AsQueryable();

        // Wyszukiwanie po imieniu i nazwisku
        if (!String.IsNullOrWhiteSpace(searchString))
        {
            autorzy = autorzy.Where(a =>
                a.Imie.Contains(searchString) ||
                a.Nazwisko.Contains(searchString));
        }

        // Sortowanie
        switch (sortOrder)
        {
            case "imie_desc":
                autorzy = autorzy.OrderByDescending(a => a.Imie);
                break;

            case "nazwisko":
                autorzy = autorzy.OrderBy(a => a.Nazwisko)
                                 .ThenBy(a => a.Imie);
                break;

            case "nazwisko_desc":
                autorzy = autorzy.OrderByDescending(a => a.Nazwisko)
                                 .ThenByDescending(a => a.Imie);
                break;

            default:
                autorzy = autorzy.OrderBy(a => a.Imie);
                break;
        }

        return View(await autorzy.ToListAsync());
    }

    // GET: AUTORS/Details/5
    [Authorize(Roles = "Bibliotekarz,Czytelnik")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var autor = await _context.Autor
            .FirstOrDefaultAsync(m => m.Id == id);

        if (autor == null)
            return NotFound();

        return View(autor);
    }

    // GET: AUTORS/Create
    [Authorize(Roles = "Bibliotekarz")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: AUTORS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Create(
        [Bind("Id,Imie,Nazwisko,Ksiazkas")] Autor autor)
    {
        if (ModelState.IsValid)
        {
            _context.Add(autor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(autor);
    }

    // GET: AUTORS/Edit/5
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var autor = await _context.Autor.FindAsync(id);

        if (autor == null)
            return NotFound();

        return View(autor);
    }

    // POST: AUTORS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,Imie,Nazwisko,Ksiazkas")] Autor autor)
    {
        if (id != autor.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(autor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AutorExists(autor.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(autor);
    }

    // GET: AUTORS/Delete/5
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var autor = await _context.Autor
            .FirstOrDefaultAsync(m => m.Id == id);

        if (autor == null)
            return NotFound();

        return View(autor);
    }

    // POST: AUTORS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Bibliotekarz")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var autor = await _context.Autor.FindAsync(id);

        if (autor == null)
            return NotFound();

        if (await _context.Ksiazka.AnyAsync(k => k.AutorId == autor.Id))
        {
            ModelState.AddModelError(
                string.Empty,
                "Nie można usunąć autora, który ma przypisane książki. Najpierw usuń jego książki lub przypisz je do innego autora.");

            return View("Delete", autor);
        }

        _context.Autor.Remove(autor);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool AutorExists(int? id)
    {
        return _context.Autor.Any(e => e.Id == id);
    }
}