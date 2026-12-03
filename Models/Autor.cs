using System.ComponentModel.DataAnnotations;

namespace App.Models;

public class Autor
{
    public int Id {get; set;}

    [Required(ErrorMessage = "Podaj imię")]
    [MaxLength(10)]
    public string Imie {get; set;} = "";

    [Required(ErrorMessage = "Podaj nazwisko")]
    [MaxLength(20)]
    public string Nazwisko {get; set;} = "";

    public ICollection<Ksiazka> Ksiazkas { get; } = new List<Ksiazka>();
}
