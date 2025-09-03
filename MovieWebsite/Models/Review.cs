using System.ComponentModel.DataAnnotations;

namespace MovieWebsite.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        public int UserId { get; set; }
        public int MovieId { get; set; }

        [Range(1, 5)]
        public int Stars { get; set; }

        public string? ReviewText { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; }
        public Movie Movie { get; set; }
    }
}