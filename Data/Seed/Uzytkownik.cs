using App.Models;
using Microsoft.AspNetCore.Identity;

namespace App.Data.Seed;

public static class UzytkownikSeed
{
    public static async Task SeedRolesAndLibrarian(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        foreach (var roleName in new[] { "Bibliotekarz", "Czytelnik" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        const string librarianEmail = "bibliotekarz@bibioteka.local";
        const string librarianPassword = "Biblioteka1!";

        var librarian = await userManager.FindByEmailAsync(librarianEmail);

        if (librarian is null)
        {
            librarian = new AppUser
            {
                UserName = librarianEmail,
                Email = librarianEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(
                librarian, librarianPassword);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Nie udało się utworzyć konta bibliotekarza: " +
                    string.Join("; ", createResult.Errors.Select(e => e.Description)));
            }
        }
        else if (!librarian.EmailConfirmed)
        {
            librarian.EmailConfirmed = true;
            await userManager.UpdateAsync(librarian);
        }

        if (!await userManager.IsInRoleAsync(librarian, "Bibliotekarz"))
        {
            var roleResult = await userManager.AddToRoleAsync(
                librarian, "Bibliotekarz");

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Nie udało się nadać roli bibliotekarza: " +
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}