using System.Net.Http.Json;
using PolitikaAPI.Model;

namespace PolitikaMauiApp.Services
{
    public class PolitikaService
    {
        private readonly HttpClient _httpClient;
        // PÉLDA LINK - Ezt cseréld a sajátodra!
        private const string GitHubRawUrl = "https://raw.githubusercontent.com/felhasznalonev/repo/main/magyar_politikusok.json";

        public PolitikaService()
        {
            _httpClient = new HttpClient();
            // GitHub kérésekhez néha szükséges egy User-Agent fejléc
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "MauiApp");
        }

        public async Task<List<MagyarPolitikus>> GetPolitikusokAsync()
        {
            try
            {
                var adatok = await _httpClient.GetFromJsonAsync<List<MagyarPolitikus>>(GitHubRawUrl);
                return adatok ?? new List<MagyarPolitikus>();
            }
            catch (Exception ex)
            {
                // Ha hiba van, kiírja a konzolra (Debug mode)
                System.Diagnostics.Debug.WriteLine($"HIBA: {ex.Message}");
                return new List<MagyarPolitikus>();
            }
        }
    }
}