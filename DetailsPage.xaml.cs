using PolitikaAPI.Model;

namespace PolitikusokMaui
{
    public partial class DetailsPage : ContentPage
    {
        public DetailsPage(MagyarPolitikus politikus)
        {
            InitializeComponent();
            BindingContext = politikus; // Itt adjuk át az adatokat a XAML-nek
        }
    }
}