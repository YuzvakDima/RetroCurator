using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using RetroCurator.Models;

namespace RetroCurator.Services
{
    public class RawgScraperService : IScraperService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "6d59eabbf1884af1bba7a1400ec40af5";

        public RawgScraperService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "RetroCurator_ThesisProject");
        }

        public async Task<Game> FetchMetadataAsync(string title, string platform)
        {
            try
            {
                var searchUrl = $"https://api.rawg.io/api/games?search={Uri.EscapeDataString(title)}&key={_apiKey}&page_size=1";
                var searchResponse = await _httpClient.GetStringAsync(searchUrl);

                using var searchDoc = JsonDocument.Parse(searchResponse);
                var results = searchDoc.RootElement.GetProperty("results");

                if (results.GetArrayLength() > 0)
                {
                    var firstGame = results[0];
                    var gameId = firstGame.GetProperty("id").GetInt32();

                    int? releaseYear = null;
                    if (firstGame.TryGetProperty("released", out var releasedProp) && releasedProp.ValueKind != JsonValueKind.Null)
                    {
                        var dateStr = releasedProp.GetString();
                        if (!string.IsNullOrEmpty(dateStr) && dateStr.Length >= 4 && int.TryParse(dateStr.Substring(0, 4), out int year))
                        {
                            releaseYear = year;
                        }
                    }

                    var coverImage = firstGame.TryGetProperty("background_image", out var bgProp) && bgProp.ValueKind != JsonValueKind.Null
                        ? bgProp.GetString() : null;

                    var detailsUrl = $"https://api.rawg.io/api/games/{gameId}?key={_apiKey}";
                    var detailsResponse = await _httpClient.GetStringAsync(detailsUrl);

                    using var detailsDoc = JsonDocument.Parse(detailsResponse);
                    var description = detailsDoc.RootElement.TryGetProperty("description_raw", out var descProp) && descProp.ValueKind != JsonValueKind.Null
                        ? descProp.GetString() : string.Empty;

                    return new Game
                    {
                        ReleaseYear = releaseYear,
                        CoverImagePath = coverImage,
                        Description = description
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RAWG API Error: {ex.Message}");
            }

            return new Game();
        }
    }
}