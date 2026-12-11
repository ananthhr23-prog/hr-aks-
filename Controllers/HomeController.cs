using CineBookApp.Data;
using CineBookApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineBookApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var featured = await _context.Movies.Where(m => m.IsFeatured).ToListAsync();
            return View(featured);
        }

        public IActionResult About() => View();

        [HttpGet]
        public IActionResult Contact() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactMessage model)
        {
            if (!ModelState.IsValid) return View(model);
            TempData["Success"] = "Thank you! Your message has been received.";
            return RedirectToAction(nameof(Contact));
        }
    }
}
