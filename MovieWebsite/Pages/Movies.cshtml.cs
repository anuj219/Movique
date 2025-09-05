// In Pages/Movies.cshtml.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieWebsite.Data;
using MovieWebsite.Models;

namespace MovieWebsite.Pages
{
    public class MoviesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // The constructor gets the database context via dependency injection
        public MoviesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // A public property to hold the list of movies for the page to display
        public IList<Movie> Movies { get; set; } = new List<Movie>();

        // This method runs when the page is requested
        public async Task OnGetAsync()
        {
            // Fetch all movies from the database, order them by title
            Movies = await _context.Movies.OrderBy(m => m.Title).ToListAsync();
        }
    }
}