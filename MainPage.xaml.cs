using PolitikaAPI.Model;
using PolitikaMauiApp.Services;
namespace PolitikusokMaui
{
    public partial class MainPage : ContentPage
    {
        // A típusnak meg kell egyeznie a létrehozott osztály nevével (PolitikaService)
        private readonly PolitikaService _service;

        public MainPage()
        {
            InitializeComponent();
            // A 'Service' helyett a pontos osztálynevet kell példányosítani
            _service = new PolitikaService();
        }


        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await FrissitAdatokat();
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            await FrissitAdatokat();
        }

        private async Task FrissitAdatokat()
        {
            // 1. Lekérjük az adatokat a szervizen keresztül
            var adatok = await _service.GetPolitikusokAsync();

            // 2. A XAML-ben definiált CollectionView-nak (PolitikusokList) adjuk át az adatokat
            // A MagyarPolitikus.ItemsSource helyett ezt használd:
            PolitikusokList.ItemsSource = adatok;
        }
        // Ezt add hozzá a MainPage osztályhoz
        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is MagyarPolitikus kivalasztott)
            {
                // Shell-en keresztüli navigáció
                await Shell.Current.Navigation.PushAsync(new DetailsPage(kivalasztott));

                // Kijelölés megszüntetése
                ((CollectionView)sender).SelectedItem = null;
            }
        }

    }
}