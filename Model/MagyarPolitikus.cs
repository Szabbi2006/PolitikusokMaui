using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolitikaAPI.Model
{
    [Table("magyar_politikusok")]
    public class MagyarPolitikus
    {
        public static List<MagyarPolitikus> ItemsSource { get; internal set; }
        public int Id { get; set; }


        public string? Nev { get; set; }
        public string? Part_Nev { get; set; }

        public string? Part_Rovidites { get; set; }
        public string? Tisztseg { get; set; }
        public string? Valasztokerulet { get; set; }
        public int Szuletesi_Ev { get; set; }
        public string? Vegzettseg { get; set; }

        public string? Leiras { get; set; }

        public bool Aktiv { get; set; } = true;

        [Column("kep_url")] // Ez mondja meg az EF-nek, hogy az adatbázisban kisbetűs a név
        public string? KepUrl { get; set; }

    public DateTime Utolso_Frissites { get; set; } = DateTime.Now;
    }
}
