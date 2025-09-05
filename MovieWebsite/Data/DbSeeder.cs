// In Data/DbSeeder.cs
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using MovieWebsite.Models;
using System.Globalization;
using Newtonsoft.Json; // We'll use this to parse the genre string

namespace MovieWebsite.Data
{
    public static class DbSeeder
    {
        // A simple class to help parse the JSON string in the 'genres' column
        private class GenreJson
        {
            public int id { get; set; }
            public string name { get; set; }
        }

        public static async Task SeedDatabaseAsync(ApplicationDbContext context)
        {
            // Check if movies already exist. If so, do nothing.
            if (await context.Movies.AnyAsync())
            {
                return; // DB has been seeded
            }

            // --- 1. Seed Genres ---
            // The genres are embedded in the movies CSV, so we'll collect them first
            var genresInDb = new Dictionary<int, Genre>();

            // --- 2. Seed Movies from CSV ---
            var moviesToSeed = new List<Movie>();
            var movieGenresToSeed = new List<MovieGenre>();

            // Define the path to the CSV file
            var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", "tmdb_5000_movies.csv");

            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    // --- START: Replace everything inside the foreach loop with this ---

                    // --- Safe Parsing Section ---
                    // TryParse will not crash if the string is empty or invalid. It will just result in 0.
                    int.TryParse((string)record.id, out int movieId);
                    double.TryParse((string)record.runtime, out double runtimeDouble);
                    double.TryParse((string)record.popularity, out double popularity);
                    double.TryParse((string)record.vote_average, out double voteAverage);
                    DateTime.TryParse((string)record.release_date, out var releaseDate);

                    // We check if the movie ID is valid. If not, we skip this row.
                    if (movieId == 0)
                    {
                        continue; // Skip this row if it has no valid ID.
                    }

                    // --- Create the Movie Object ---
                    var movie = new Movie
                    {
                        MovieId = movieId,
                        Title = (string)record.title,
                        Overview = (string)record.overview,
                        ReleaseDate = releaseDate,
                        Runtime = (int)runtimeDouble, // Safely cast the parsed double
                        PosterPath = null,
                        Popularity = popularity,
                        VoteAverage = voteAverage
                    };
                    moviesToSeed.Add(movie);

                    // --- Parse Genres (this part remains the same) ---
                    var genreJsonString = (string)record.genres;
                    if (!string.IsNullOrEmpty(genreJsonString))
                    {
                        try // Add a try-catch here for safety
                        {
                            var parsedGenres = JsonConvert.DeserializeObject<List<GenreJson>>(genreJsonString);
                            foreach (var parsedGenre in parsedGenres)
                            {
                                if (!genresInDb.ContainsKey(parsedGenre.id))
                                {
                                    genresInDb.Add(parsedGenre.id, new Genre { GenreId = parsedGenre.id, Name = parsedGenre.name });
                                }
                                movieGenresToSeed.Add(new MovieGenre { MovieId = movie.MovieId, GenreId = parsedGenre.id });
                            }
                        }
                        catch (JsonReaderException)
                        {
                            // Ignore rows with badly formatted genre JSON
                        }
                    };
                    // --- END: Replacement block ---

                    // The rest of the loop for parsing genres...
                }
            }

            // --- 3. Save Everything to the Database ---
            if (!await context.Genres.AnyAsync())
            {
                await context.Genres.AddRangeAsync(genresInDb.Values);
            }
            if (!await context.Movies.AnyAsync())
            {
                await context.Movies.AddRangeAsync(moviesToSeed);
            }
            if (!await context.MovieGenres.AnyAsync())
            {
                await context.MovieGenres.AddRangeAsync(movieGenresToSeed);
            }

            await context.SaveChangesAsync();
        }
    }
}