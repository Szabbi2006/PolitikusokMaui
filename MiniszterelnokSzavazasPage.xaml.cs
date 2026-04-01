namespace PolitikusokMaui
{
    public static class MESzavazatTarolo
    {
        public static Dictionary<string, int> Statisztika = new Dictionary<string, int>
        {
            { "Orbán Viktor", 0 },
            { "Magyar Péter", 0 },
            { "Toroczkai László", 0 },
            { "Dobrev Klára", 0 },
            { "Kovács Gergely", 0 },
            { "Bálint Szabolcs", 0 }
        };
    }

    public partial class MiniszterelnokSzavazasPage : ContentPage
    {
        public MiniszterelnokSzavazasPage()
        {
            InitializeComponent();
        }

        private async void OnMESzavazasClicked(object sender, EventArgs e)
        {
            // 1. Speciális ellenõrzés Magyar Péterre
            if (rbMagyar.IsChecked)
            {
                await DisplayAlert("Rendszerüzenet", "Rá nem lehet szavazni mert brüsszeli bérenc", "OK");
                return; // Kilépünk a metódusból, így nem mentõdik el a szavazat
            }

            string jelolt = "";

            if (rbOrban.IsChecked) jelolt = "Orbán Viktor";
            else if (rbToroczkai.IsChecked) jelolt = "Toroczkai László";
            else if (rbDobrev.IsChecked) jelolt = "Dobrev Klára";
            else if (rbKovacs.IsChecked) jelolt = "Kovács Gergely";
            else if (rbBalint.IsChecked) jelolt = "Bálint Szabolcs";

            // 2. Ellenõrizzük, hogy választott-e valakit
            if (string.IsNullOrEmpty(jelolt))
            {
                await DisplayAlert("Hiba", "Válassz egy jelöltet!", "OK");
                return;
            }

            // 3. Szavazat mentése (csak a többi jelölt esetén fut le)
            MESzavazatTarolo.Statisztika[jelolt]++;

            // 4. Eredmények összesítése és kiíratása
            string eredmeny = string.Join("\n", MESzavazatTarolo.Statisztika
                .OrderByDescending(x => x.Value)
                .Select(p => $"{p.Key}: {p.Value} voks"));

            await DisplayAlert("Szavazat rögzítve",
                $"Választottad: {jelolt}\n\nAktuális állás:\n{eredmeny}", "OK");
        }
    }
}