using System.ComponentModel.DataAnnotations;

namespace MovieWebsite.Models
{
    public class Watchlist
    {
        [Key]
        public int WatchlistId { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; }
        public Movie Movie { get; set; }
    }
}