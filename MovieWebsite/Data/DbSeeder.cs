using Microsoft.EntityFrameworkCore;
using MovieWebsite.Models;
using MovieWebsite.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovieWebsite.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDatabaseAsync(ApplicationDbContext context, TMDbService tmdbService)
        {
            

            //Check the Genres table 
            
            if (await context.Genres.AnyAsync())
            {
                return; // DB has been seeded, do nothing.
            }

            

            // --- Step 1: Seed the Genres First ---
            var genres = new List<Genre>
            {
                new Genre { GenreId = 28, Name = "Action" },
                new Genre { GenreId = 12, Name = "Adventure" },
                new Genre { GenreId = 16, Name = "Animation" },
                new Genre { GenreId = 35, Name = "Comedy" },
                new Genre { GenreId = 80, Name = "Crime" },
                new Genre { GenreId = 99, Name = "Documentary" },
                new Genre { GenreId = 18, Name = "Drama" },
                new Genre { GenreId = 10751, Name = "Family" },
                new Genre { GenreId = 14, Name = "Fantasy" },
                new Genre { GenreId = 36, Name = "History" },
                new Genre { GenreId = 27, Name = "Horror" },
                new Genre { GenreId = 10402, Name = "Music" },
                new Genre { GenreId = 9648, Name = "Mystery" },
                new Genre { GenreId = 10749, Name = "Romance" },
                new Genre { GenreId = 878, Name = "Science Fiction" },
                new Genre { GenreId = 10770, Name = "TV Movie" },
                new Genre { GenreId = 53, Name = "Thriller" },
                new Genre { GenreId = 10752, Name = "War" },
                new Genre { GenreId = 37, Name = "Western" }
            };

            await context.Genres.AddRangeAsync(genres);
            await context.SaveChangesAsync(); // CHANGE 1: Save genres to the database immediately.

            // CHANGE 2: Create a dictionary for quick lookups of the genres we just saved.
            var genreDictionary = genres.ToDictionary(g => g.GenreId);

            // --- Step 2: Seed the Movies and Their Relationships ---
            var tmdbMovies = await tmdbService.GetPopularMoviesAsync();
            var moviesToAdd = new List<Movie>();

            foreach (var tmdbMovie in tmdbMovies)
            {
                var movie = new Movie
                {
                    MovieId = tmdbMovie.Id,
                    Title = tmdbMovie.Title,
                    Overview = tmdbMovie.Overview,
                    ReleaseDate = DateTime.TryParse(tmdbMovie.ReleaseDate, out var date) ? date : DateTime.MinValue,
                    PosterPath = $"https://image.tmdb.org/t/p/w500{tmdbMovie.PosterPath}",
                    Popularity = tmdbMovie.Popularity,
                    VoteAverage = tmdbMovie.VoteAverage,
                    MovieGenres = new List<MovieGenre>() // Initialize the collection
                };

                foreach (var genreId in tmdbMovie.GenreIds)
                {
                    // CHANGE 3: Look up the genre from our dictionary.
                    if (genreDictionary.TryGetValue(genreId, out var existingGenre))
                    {
                        // Create the relationship using the actual tracked Genre object.
                        movie.MovieGenres.Add(new MovieGenre { Movie = movie, Genre = existingGenre });
                    }
                }
                moviesToAdd.Add(movie);

            }

            await context.Movies.AddRangeAsync(moviesToAdd);
            await context.SaveChangesAsync();
        }
    }
}