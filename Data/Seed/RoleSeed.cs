using App.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Data.Seed;

public static class RoleSeed 
{
    public static void SeedRole(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole()
        {
            Id = "b96445b7-beaf-4a8a-bdbc-075bdecae61b",
            Name = "Bibliotekarz",
            NormalizedName = "BIBLIOTEKARZ",
            ConcurrencyStamp = "0d7c1270-9268-40aa-bc00-ee4e88ad7940"
        });

        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole()
        {
            Id = "u96665b7-heaa-4g8a-bdbc-031bdecae6sb",
            Name = "Czytelnik",
            NormalizedName = "CZYTELNIK",
            ConcurrencyStamp = "0d7c1270-9268-40aa-bc00-ee4e88ad7940"
        });
    }
}