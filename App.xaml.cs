namespace PolitikusokMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Ezt cseréld le, hogy az AppShell-t használja az app
            MainPage = new AppShell();
        }
    }
}