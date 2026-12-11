using CineBookApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CineBookApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Booking> Bookings => Set<Booking>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Interstellar Horizon",
                    Genre = "Sci-Fi / Adventure",
                    Duration = "2h 28m",
                    Rating = "PG-13",
                    Synopsis = "A crew of explorers travels through a newly discovered wormhole to secure humanity's future.",
                    PosterUrl = "https://via.placeholder.com/300x420/1a1a2e/ffffff?text=Interstellar+Horizon",
                    TicketPrice = 12.50m,
                    IsFeatured = true
                },
                new Movie
                {
                    Id = 2,
                    Title = "The Midnight Heist",
                    Genre = "Action / Thriller",
                    Duration = "2h 05m",
                    Rating = "R",
                    Synopsis = "An elite team attempts an impossible vault breach during a city-wide blackout.",
                    PosterUrl = "https://via.placeholder.com/300x420/16213e/ffffff?text=The+Midnight+Heist",
                    TicketPrice = 14.00m,
                    IsFeatured = true
                },
                new Movie
                {
                    Id = 3,
                    Title = "Echoes of Autumn",
                    Genre = "Drama / Romance",
                    Duration = "1h 54m",
                    Rating = "PG",
                    Synopsis = "Two strangers reconnect in a coastal town ten years after a life-changing summer.",
                    PosterUrl = "https://via.placeholder.com/300x420/0f3460/ffffff?text=Echoes+of+Autumn",
                    TicketPrice = 11.00m,
                    IsFeatured = false
                }
            );
        }
    }
}
