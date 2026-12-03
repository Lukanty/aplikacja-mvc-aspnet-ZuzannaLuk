using App.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Data;

public static class EgzemplarzSeed
{
        
    public static async Task SeedEgzemplarz(ApplicationDbContext context)
    {
        if (await context.Egzemplarz.AnyAsync())
        {
            return;
        }

        var ksiazki = await context.Ksiazka.ToListAsync();

        if (ksiazki.Count == 0)
        {
            return;
        }

        var egzemplarze = new List<Egzemplarz>();

        foreach (var ksiazka in ksiazki)
        {
            int ile = ksiazka.Id % 3 + 1;

            for (int i = 1; i <= ile; i++)
            {
                egzemplarze.Add(new Egzemplarz
                {
                    KsiazkaId = ksiazka.Id,
                    Sygnatura = $"K{ksiazka.Id:000}-{i:000}"
                });
            }
        }

        context.Egzemplarz.AddRange(egzemplarze);
        await context.SaveChangesAsync();
    }
    
}