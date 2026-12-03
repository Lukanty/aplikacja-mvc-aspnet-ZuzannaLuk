using App.Models;
using Microsoft.EntityFrameworkCore;

namespace App.Data.Seed;

public static class AutorSeed 
{
    public static void SeedAutor(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autor>().HasData(
        
            new Autor { Id = 1, Imie = "Ranpo", Nazwisko = "Edogawa" },
            new Autor { Id = 2, Imie = "Akiko", Nazwisko = "Yosano" },
            new Autor { Id = 3, Imie = "Chuuya", Nazwisko = "Nakahara" },
            new Autor { Id = 4, Imie = "Ryunosuke", Nazwisko = "Akutagawa" },
            new Autor { Id = 5, Imie = "Doppo", Nazwisko = "Kunikida" },
            new Autor { Id = 6, Imie = "Atsushi", Nazwisko = "Nakajima" },
            new Autor { Id = 7, Imie = "Junichiro", Nazwisko = "Tanizaki" },
            new Autor { Id = 8, Imie = "Ango", Nazwisko = "Sakaguchi" },
            new Autor { Id = 9, Imie = "Yukichi", Nazwisko = "Fukuzawa" },
            new Autor { Id = 10, Imie = "Teruko", Nazwisko = "Okura" },
            new Autor { Id = 11, Imie = "Anya", Nazwisko = "Koda" },
            new Autor { Id = 12, Imie = "Yukito", Nazwisko = "Ayatsuji" },
            new Autor { Id = 13, Imie = "Ichiyou", Nazwisko = "Higuchi" },
            new Autor { Id = 14, Imie = "Katai", Nazwisko = "Tayama" },
            new Autor { Id = 15, Imie = "Kenj", Nazwisko = "Miyazawa" },
            new Autor { Id = 16, Imie = "Kyouka", Nazwisko = "Izumi" },
            new Autor { Id = 17, Imie = "Kyūsaku", Nazwisko = "Yumeno" },
            new Autor { Id = 18, Imie = "Koyo", Nazwisko = "Ozaki" },
            new Autor { Id = 19, Imie = "Michizou", Nazwisko = "Tachihara" },
            new Autor { Id = 20, Imie = "Mizuki", Nazwisko = "Tsujimura" },
            new Autor { Id = 21, Imie = "Motojirou", Nazwisko = "Kajii" },
            new Autor { Id = 22, Imie = "Mushitarou", Nazwisko = "Oguri" },
            new Autor { Id = 23, Imie = "Soseki", Nazwisko = "Natsume" },
            new Autor { Id = 24, Imie = "Haruki", Nazwisko = "Murakami" },
            new Autor { Id = 25, Imie = "Ougai", Nazwisko = "Mori" },
            new Autor { Id = 26, Imie = "Ryuro", Nazwisko = "Hirotsu" },
            new Autor { Id = 27, Imie = "Tatsuhiko", Nazwisko = "Shibusawa" },
            new Autor { Id = 28, Imie = "Tecchou", Nazwisko = "Suehiro" },
            new Autor { Id = 29, Imie = "Sakunosuke", Nazwisko = "Oda" },
            new Autor { Id = 30, Imie = "Osamu", Nazwisko = "Dazai" }
        );
    }
    
}
