using System.Security.Claims;
using CineBookApp.Data;
using CineBookApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineBookApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MoviesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Movies.ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            return movie == null ? NotFound() : View(movie);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Book(int id, DateTime? date)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            var selectedDate = date ?? DateTime.Today.AddDays(1);
            var bookedSeats = await _context.Bookings
                .Where(b => b.MovieId == id && b.ShowDate.Date == selectedDate.Date)
                .Select(b => b.SelectedSeats)
                .ToListAsync();

            ViewBag.Movie = movie;
            ViewBag.SelectedDate = selectedDate.ToString("yyyy-MM-dd");
            ViewBag.OccupiedSeats = string.Join(",", bookedSeats)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToHashSet();

            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(int movieId, DateTime showDate, string showTime, string selectedSeats)
        {
            var movie = await _context.Movies.FindAsync(movieId);
            if (movie == null || string.IsNullOrWhiteSpace(selectedSeats))
            {
                TempData["Error"] = "Please select at least one seat.";
                return RedirectToAction(nameof(Book), new { id = movieId, date = showDate });
            }

            var seatList = selectedSeats.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var booking = new Booking
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                MovieId = movieId,
                ShowDate = showDate,
                ShowTime = showTime,
                SelectedSeats = string.Join(", ", seatList),
                TotalAmount = seatList.Length * movie.TicketPrice
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Booked {seatList.Length} ticket(s) for {movie.Title}!";
            return RedirectToAction(nameof(MyBookings));
        }

        [Authorize]
        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var history = await _context.Bookings
                .Include(b => b.Movie)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookedOn)
                .ToListAsync();

            return View(history);
        }
    }
}
