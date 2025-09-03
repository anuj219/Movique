// In Data/DbSeeder.cs
using Microsoft.EntityFrameworkCore;
using MovieWebsite.Models;
using MovieWebsite.Services;

namespace MovieWebsite.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDatabaseAsync(ApplicationDbContext context, TMDbService tmdbService)
        {
            // Important: Check if movies already exist in the database.
            // If they do, we don't need to do anything.
            if (await context.Movies.AnyAsync())
            {
                return; // DB has been seeded
            }

            var tmdbMovies = await tmdbService.GetPopularMoviesAsync();

            var moviesToAdd = new List<Movie>();

            // This is a pre-defined list of TMDb genres.
            // In a real-world app, you might fetch this from the API as well.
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
                    // We will add genres relationships below
                };
                moviesToAdd.Add(movie);

                foreach (var genreId in tmdbMovie.GenreIds)
                {
                    movie.MovieGenres.Add(new MovieGenre { MovieId = movie.MovieId, GenreId = genreId });
                }
            }

            await context.Movies.AddRangeAsync(moviesToAdd);
            await context.SaveChangesAsync();
        }
    }
}