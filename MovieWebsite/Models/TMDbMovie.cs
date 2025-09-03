// In Models/TMDbMovie.cs
using Newtonsoft.Json;

namespace MovieWebsite.Models
{
    // This class matches the structure of a single movie from TMDb
    public class TMDbMovie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Overview { get; set; }

        [JsonProperty("release_date")]
        public string ReleaseDate { get; set; }

        [JsonProperty("poster_path")]
        public string? PosterPath { get; set; }

        public double Popularity { get; set; }

        [JsonProperty("vote_average")]
        public double VoteAverage { get; set; }

        [JsonProperty("genre_ids")]
        public List<int> GenreIds { get; set; } = new List<int>();
    }

    // This class matches the overall structure of the API response
    public class TMDbApiResponse
    {
        public List<TMDbMovie> Results { get; set; } = new List<TMDbMovie>();
    }
}