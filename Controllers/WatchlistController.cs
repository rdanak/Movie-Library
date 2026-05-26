using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieLibrary.Models;
using System.Security.Claims;

namespace MovieLibrary.Controllers
{
    [Authorize]
    public class WatchlistController : Controller
    {
        private readonly MovieLibraryContext _context;

        public WatchlistController(MovieLibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            var items = await _context.WatchlistItems
                .Include(w => w.Film)
                .Where(w => w.UserId == userId)
                .ToListAsync();
                
            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int filmId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var exists = await _context.WatchlistItems.AnyAsync(w => w.UserId == userId && w.FilmId == filmId);

            if (!exists)
            {
                _context.WatchlistItems.Add(new WatchlistItem { UserId = userId, FilmId = filmId });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Films");
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var item = await _context.WatchlistItems
                .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

            if (item != null)
            {
                _context.WatchlistItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}