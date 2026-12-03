using System.ComponentModel.DataAnnotations;

namespace App.Models;

public class Egzemplarz
{
    public int Id { get; set; }

    [Required]
    public int KsiazkaId { get; set; }

    [Required(ErrorMessage = "Podaj sygnaturę")]
    public string Sygnatura { get; set; } = "";

    public Ksiazka? Ksiazka { get; set; }

    public ICollection<Wypozyczenia> Wypozyczenia { get; set; } = new List<Wypozyczenia>();
}