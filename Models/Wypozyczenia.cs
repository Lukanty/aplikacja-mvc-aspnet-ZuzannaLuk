using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Models;

public class Wypozyczenia
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";

    public AppUser? User { get; set; }

    public int EgzemplarzId { get; set; }

    public Egzemplarz? Egzemplarz { get; set; }

    public DateTime DataWypozyczenia { get; set; }

    public DateTime? DataZwrotu { get; set; }

    [NotMapped]
    public DateTime TerminZwrotu => DataWypozyczenia.AddDays(14);

}
