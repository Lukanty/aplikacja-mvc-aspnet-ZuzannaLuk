using Microsoft.AspNetCore.Identity;

namespace App.Models
{
    public class AppUser : IdentityUser
    {
        public ICollection<Wypozyczenia> Wypozyczenia { get; set; } = new List<Wypozyczenia>();
    }
}