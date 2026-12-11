using System.ComponentModel.DataAnnotations;

namespace CineBookApp.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public decimal TicketPrice { get; set; }
        public bool IsFeatured { get; set; }
    }

    public class Booking
    {
        public int Id { get; set; }
        [Required] public string UserId { get; set; } = string.Empty;
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        [Required] public DateTime ShowDate { get; set; }
        [Required] public string ShowTime { get; set; } = "7:00 PM";
        [Required] public string SelectedSeats { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime BookedOn { get; set; } = DateTime.UtcNow;
    }

    public class ContactMessage
    {
        [Required] public string Name { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Message { get; set; } = string.Empty;
    }
}
