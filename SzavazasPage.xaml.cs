using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Linq;

namespace PolitikusokMaui
{
    // Segédosztály a statisztikák tárolásához
    public static class SzavazatTarolo
    {
        public static Dictionary<string, int> Statisztika = new Dictionary<string, int>
        {
            { "Fidesz", 0 },
            { "TISZA", 0 },
            { "DK", 0 },
            { "Mi Hazánk", 0 },
            { "MKKP", 0 }
        };
    }

    public partial class SzavazasPage : ContentPage
    {
        public SzavazasPage()
        {
            InitializeComponent();
        }

        private async void OnSzavazasClicked(object sender, EventArgs e)
        {
            string valasztottPart = "";

            if (rbFidesz.IsChecked) valasztottPart = "Fidesz";
            else if (rbTisza.IsChecked) valasztottPart = "TISZA";
            else if (rbDK.IsChecked) valasztottPart = "DK";
            else if (rbMiHazank.IsChecked) valasztottPart = "Mi Hazánk";
            else if (rbMKKP.IsChecked) valasztottPart = "MKKP";

            if (string.IsNullOrEmpty(valasztottPart))
            {
                await DisplayAlert("Figyelem", "Kérlek, válassz egy pártot!", "OK");
                return;
            }

            // Szavazat hozzáadása a tárolóhoz
            SzavazatTarolo.Statisztika[valasztottPart]++;

            // Eredmények összesítése egy szöveggé
            string eredmenyek = string.Join("\n", SzavazatTarolo.Statisztika
                .Select(p => $"{p.Key}: {p.Value} szavazat"));

            await DisplayAlert("Sikeres szavazás!",
                $"Köszönjük a voksodat: {valasztottPart}\n\nJelenlegi állás:\n{eredmenyek}",
                "OK");
        }
    }
}