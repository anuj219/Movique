// In Services/TMDbService.cs
using MovieWebsite.Models;
using Newtonsoft.Json;

namespace MovieWebsite.Services
{
    public class TMDbService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public TMDbService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<List<TMDbMovie>> GetPopularMoviesAsync()
        {
            // Retrieve the API key from User Secrets
            var apiKey = _configuration["TMDb:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("TMDb API Key not found in configuration.");
            }

            var allMovies = new List<TMDbMovie>();

            // TMDb API lets you fetch one "page" of results at a time.
            // Let's fetch the first 5 pages to get a good number of movies.
            for (int page = 1; page <= 5; page++)
            {
                var response = await _httpClient.GetAsync($"https://api.themoviedb.org/3/movie/popular?api_key={apiKey}&page={page}");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<TMDbApiResponse>(content);
                if (apiResponse?.Results != null)
                {
                    allMovies.AddRange(apiResponse.Results);
                }
            }

            return allMovies;
        }
    }
}