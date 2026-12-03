using App.Data.Seed;
using App.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    public DbSet<Wypozyczenia> Wypozyczenia { get; set; } = default!;
    public DbSet<Ksiazka> Ksiazka { get; set; } = default!;
    public DbSet<Autor> Autor { get; set; } = default!;
    public DbSet<Egzemplarz> Egzemplarz { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Autor -> Ksiazka
        modelBuilder.Entity<Autor>()
            .HasMany(a => a.Ksiazkas)
            .WithOne(k => k.Autor)
            .HasForeignKey(k => k.AutorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ksiazka -> Egzemplarz
        modelBuilder.Entity<Egzemplarz>()
            .HasOne(e => e.Ksiazka)
            .WithMany(k => k.Egzemplarze)
            .HasForeignKey(e => e.KsiazkaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unikalna sygnatura
        modelBuilder.Entity<Egzemplarz>()
            .HasIndex(e => e.Sygnatura)
            .IsUnique();

        // Egzemplarz -> Wypozyczenia
        modelBuilder.Entity<Wypozyczenia>()
            .HasOne(w => w.Egzemplarz)
            .WithMany(e => e.Wypozyczenia)
            .HasForeignKey(w => w.EgzemplarzId)
            .OnDelete(DeleteBehavior.Restrict);

        // User -> Wypozyczenia
        modelBuilder.Entity<Wypozyczenia>()
            .HasOne(w => w.User)
            .WithMany(u => u.Wypozyczenia)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Jeden aktywny wynajem na egzemplarz
        modelBuilder.Entity<Wypozyczenia>()
            .HasIndex(w => w.EgzemplarzId)
            .HasFilter("[DataZwrotu] IS NULL")
            .IsUnique();

        // Właściwości obliczane
        modelBuilder.Entity<Ksiazka>()
            .Ignore(k => k.IloscEgzemplarzy)
            .Ignore(k => k.DostepneEgzemplarze)
            .Ignore(k => k.CzyDostepna);

        // Seedowanie
        modelBuilder.SeedAutor();
        modelBuilder.SeedKsiazka();
        modelBuilder.SeedRole();
    }
}